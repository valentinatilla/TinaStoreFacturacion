using TinaStore.Application.DTOs;
using TinaStore.Application.Helpers;
using TinaStore.Application.Interfaces;
using TinaStore.Domain.Entities;
using TinaStore.Domain.Enums;
using TinaStore.Domain.Interfaces;

namespace TinaStore.Application.Services;

public sealed class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _repo;
    private readonly IRepository<StoreSettings> _settings;
    private readonly IAppClock _clock;

    public DashboardService(IDashboardRepository repo, IRepository<StoreSettings> settings, IAppClock clock)
    {
        _repo = repo;
        _settings = settings;
        _clock = clock;
    }

    private static string StatusEnEspanol(InvoiceStatus status)
        => InvoiceStatusHelper.EnEspanol(status);

    public async Task<DashboardDto> GetSummaryAsync()
    {
        var ahora = _clock.Now;
        var hoyInicio = ahora.Date;
        var hoyFin = hoyInicio.AddDays(1).AddTicks(-1);
        var semanaInicio = hoyInicio.AddDays(-6);
        var mesInicio = new DateTime(ahora.Year, ahora.Month, 1);
        var hace7Dias = hoyInicio.AddDays(-6);

        var ventasHoy = await _repo.GetSalesTodayAsync(hoyInicio, hoyFin);
        var cantidadHoy = await _repo.GetInvoiceCountTodayAsync(hoyInicio, hoyFin);
        var ventasSemana = await _repo.GetSalesWeekAsync(semanaInicio);
        var ventasMes = await _repo.GetSalesMonthAsync(mesInicio);
        var totalPorCobrar = await _repo.GetTotalReceivableAsync();
        var clientesConDeuda = await _repo.GetCustomersWithDebtAsync();

        var settings = await _settings.GetByIdAsync(1)
            ?? throw new InvalidOperationException("No se encontró la configuración de la tienda.");

        var ahoraCaja = _clock.Now;
        var cajaDesdeUtc = settings.CashBaselineDateUtc;

        // Compatibilidad: algunas bases guardaron la fecha base en UTC (campo histórico)
        // pero los movimientos se auditan en hora local UTC-5. Convertimos una sola vez.
        if (cajaDesdeUtc.HasValue && cajaDesdeUtc.Value > ahoraCaja.AddHours(1))
        {
            cajaDesdeUtc = cajaDesdeUtc.Value.AddHours(-5);
            settings.CashBaselineDateUtc = cajaDesdeUtc;
            await _settings.UpdateAsync(settings);
            await _settings.SaveChangesAsync();
        }

        // Si la base de caja aún no está definida (o quedó en el futuro),
        // fijarla una sola vez para no mover la ventana de cálculo en cada consulta.
        if (!cajaDesdeUtc.HasValue || cajaDesdeUtc.Value > ahoraCaja)
        {
            cajaDesdeUtc = ahoraCaja;
            settings.CashBaselineDateUtc = cajaDesdeUtc;
            await _settings.UpdateAsync(settings);
            await _settings.SaveChangesAsync();
        }

        var cajaBase = settings.CashBaselineAmount;
        var fechaBaseCaja = cajaDesdeUtc!.Value;
        var ingresosCaja = await _repo.GetInitialSalesPaymentsSinceAsync(fechaBaseCaja);
        var egresosCaja = await _repo.GetActiveExpensesSinceAsync(fechaBaseCaja);

        // Protección ante descalce histórico: si la diferencia acumulada es atípicamente alta,
        // reanclar desde el momento actual para respetar la regla de "desde ahora".
        var netoMovimientos = ingresosCaja - egresosCaja;
        if (Math.Abs(netoMovimientos) > 50_000_000m)
        {
            fechaBaseCaja = ahoraCaja;
            settings.CashBaselineDateUtc = fechaBaseCaja;
            await _settings.UpdateAsync(settings);
            await _settings.SaveChangesAsync();
            ingresosCaja = 0;
            egresosCaja = 0;
        }

        var dineroActualCaja = cajaBase + ingresosCaja - egresosCaja;

        var gastosHoy = await _repo.GetExpensesTodayAsync(hoyInicio, hoyFin);
        var gastosMes = await _repo.GetExpensesMonthAsync(mesInicio);
        var productosStockBajo = await _repo.GetLowStockCountAsync();
        var totalProductosActivos = await _repo.GetActiveProductCountAsync();

        var ultimasFacturas = (await _repo.GetLastInvoicesTodayAsync(hoyInicio, hoyFin, 5))
            .Select(i => new InvoiceSummaryDto(
                i.Id, i.InvoiceNumber, i.InvoiceDate,
                i.Customer?.FullName ?? string.Empty,
                i.Total, i.Balance, i.Status, StatusEnEspanol(i.Status), i.AmountPaid))
            .ToList();

        var topDeudores = (await _repo.GetTopDebtorsAsync(5))
            .Select(a => new DeudorResumenDto(
                a.CustomerId,
                a.Customer?.FullName ?? string.Empty,
                a.Customer?.Phone,
                a.Balance))
            .ToList();

        var topRaw = await _repo.GetTopProductThisMonthAsync(mesInicio);
        ProductoEstrellaDto? productoEstrella = topRaw.HasValue
            ? new ProductoEstrellaDto(
                topRaw.Value.ProductId,
                topRaw.Value.ProductName,
                topRaw.Value.Sku,
                topRaw.Value.Units,
                topRaw.Value.Revenue)
            : null;

        var tendencia = (await _repo.GetSalesLast7DaysAsync(hace7Dias))
            .Select(t => new VentaDiariaDto(t.Fecha, t.Total))
            .ToList();

        return new DashboardDto(
            ventasHoy, cantidadHoy, ventasSemana, ventasMes,
            totalPorCobrar, clientesConDeuda,
            dineroActualCaja,
            gastosHoy, gastosMes,
            productosStockBajo, totalProductosActivos,
            ultimasFacturas, topDeudores,
            productoEstrella, tendencia);
    }
}

