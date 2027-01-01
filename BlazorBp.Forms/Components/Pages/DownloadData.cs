// <copyright file="DownloadData.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Components.Pages;

using BlazorBp.Forms.Models.Ad;
using BlazorBp.Forms.Models.Ag;
using BlazorBp.Forms.Models.Am;
using BlazorBp.Forms.Models.En;
using BlazorBp.Forms.Models.Fz;
using BlazorBp.Forms.Models.Hh;
using BlazorBp.Forms.Models.Sb;
using BlazorBp.Forms.Models.Tb;
using BlazorBp.Forms.Models.Wp;
using BlazorSpa.Base;
using BlazorSpa.Base.Services;
using BlazorSpa.Core.Base;
using CSBP.Services.Apis.Services;
using CSBP.Services.Base;
using Microsoft.AspNetCore.Http;

/// <summary>
/// Komponente zum Lesen der Download-Daten.
/// </summary>
public static class DownloadData
{
  /// <summary>Daten für CSV-Dateien lesen.</summary>
  /// <param name="page">Betroffene Seite, z.B. "AG100".</param>
  /// <param name="id">Betroffene Formular-ID.</param>
  /// <param name="context">Betroffener HttpContext.</param>
  /// <param name="sp">Betroffener IServiceProvider.</param>
  /// <returns>CSV-String oder null sowie Fehlermeldung.</returns>
  public static (string? Wert, string? Fehler) GetCsv(string page, string id, HttpContext context, IServiceProvider sp)
  {
    var s = context?.Session;
    string? fehler = null;
    if (!string.IsNullOrEmpty(page) && !string.IsNullOrEmpty(id) && s != null)
    {
      page = page.ToUpper();
      var daten = new ServiceDaten(s.GetUserDaten());
      ServiceErgebnis<string>? r = null;
      switch (page)
      {
        case "AD100":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularFormModel<TableModelBase<AG100TableRowModel>>(s, page, id)?.ReadModel;
            var sv = sp.GetService(typeof(IAddressService)) as IAddressService;
            r = sv?.GetCsvString(daten, page, rm);
            break;
          }
        case "AD200":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularFormModel<TableModelBase<AD200Model>>(s, page, id)?.ReadModel;
            var sv = sp.GetService(typeof(IAddressService)) as IAddressService;
            r = sv?.GetCsvString(daten, page, rm);
            break;
          }
        case "AG100":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularTableModel<TableModelBase<AG100TableRowModel>>(s, page, id)?.ReadModel;
            var sv = sp.GetService(typeof(IClientService)) as IClientService;
            r = sv?.GetCsvString(daten, page, rm);
            break;
          }
        case "AG200":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularTableModel<TableModelBase<AG200TableRowModel>>(s, page, id)?.ReadModel;
            var sv = sp.GetService(typeof(IClientService)) as IClientService;
            r = sv?.GetCsvString(daten, page, rm);
            break;
          }
        case "AM500":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularTableModel<TableModelBase<AM500TableRowModel>>(s, page, id)?.ReadModel;
            var sv = sp.GetService(typeof(IClientService)) as IClientService;
            r = sv?.GetCsvString(daten, page, rm);
            break;
          }
        case "EN100":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularTableModel<TableModelBase<EN100TableRowModel>>(s, page, id)?.ReadModel;
            var pm = BlazorComponentBaseStatic.ReadFormularFormModel<EN100Model>(s, page, id);
            var sv = sp.GetService(typeof(IEnergyService)) as IEnergyService;
            r = sv?.GetCsvString(daten, page, rm, !(pm?.Auchinaktiv ?? false));
            break;
          }
        case "FZ200":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularTableModel<TableModelBase<FZ200TableRowModel>>(s, page, id)?.ReadModel;
            var sv = sp.GetService(typeof(IPrivateService)) as IPrivateService;
            r = sv?.GetCsvString(daten, page, rm);
            break;
          }
        case "FZ250":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularTableModel<TableModelBase<FZ250TableRowModel>>(s, page, id)?.ReadModel;
            var sv = sp.GetService(typeof(IPrivateService)) as IPrivateService;
            r = sv?.GetCsvString(daten, page, rm);
            break;
          }
        case "FZ300":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularTableModel<TableModelBase<FZ300TableRowModel>>(s, page, id)?.ReadModel;
            var sv = sp.GetService(typeof(IPrivateService)) as IPrivateService;
            r = sv?.GetCsvString(daten, page, rm);
            break;
          }
        case "FZ320":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularTableModel<TableModelBase<FZ320TableRowModel>>(s, page, id)?.ReadModel;
            var sv = sp.GetService(typeof(IPrivateService)) as IPrivateService;
            r = sv?.GetCsvString(daten, page, rm);
            break;
          }
        case "FZ340":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularTableModel<TableModelBase<FZ340TableRowModel>>(s, page, id)?.ReadModel;
            var pm = BlazorComponentBaseStatic.ReadFormularFormModel<FZ340Model>(s, page, id);
            var sv = sp.GetService(typeof(IPrivateService)) as IPrivateService;
            r = sv?.GetCsvString(daten, page, rm, pm?.Autor, pm?.Serie);
            break;
          }
        case "FZ700":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularTableModel<TableModelBase<FZ700TableRowModel>>(s, page, id)?.ReadModel;
            var sv = sp.GetService(typeof(IPrivateService)) as IPrivateService;
            r = sv?.GetCsvString(daten, page, rm);
            break;
          }
        case "HH200":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularTableModel<TableModelBase<HH200TableRowModel>>(s, page, id)?.ReadModel;
            var sv = sp.GetService(typeof(IBudgetService)) as IBudgetService;
            r = sv?.GetCsvString(daten, page, rm);
            break;
          }
        case "HH300":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularTableModel<TableModelBase<HH300TableRowModel>>(s, page, id)?.ReadModel;
            var sv = sp.GetService(typeof(IBudgetService)) as IBudgetService;
            r = sv?.GetCsvString(daten, page, rm);
            break;
          }
        case "HH400":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularTableModel<TableModelBase<HH400TableRowModel>>(s, page, id)?.ReadModel;
            var pm = BlazorComponentBaseStatic.ReadFormularFormModel<HH400Model>(s, page, id);
            var sv = sp.GetService(typeof(IBudgetService)) as IBudgetService;
            r = sv?.GetCsvString(daten, page, rm, pm?.Kennzeichen != "0", pm?.Von, pm?.Bis, pm?.Konto, pm?.Betrag);
            break;
          }
        case "SB200":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularTableModel<TableModelBase<SB200TableRowModel>>(s, page, id)?.ReadModel;
            var sv = sp.GetService(typeof(IPedigreeService)) as IPedigreeService;
            r = sv?.GetCsvString(daten, page, rm);
            break;
          }
        case "SB300":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularTableModel<TableModelBase<SB300TableRowModel>>(s, page, id)?.ReadModel;
            var sv = sp.GetService(typeof(IPedigreeService)) as IPedigreeService;
            r = sv?.GetCsvString(daten, page, rm);
            break;
          }
        case "SB400":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularTableModel<TableModelBase<SB400TableRowModel>>(s, page, id)?.ReadModel;
            var sv = sp.GetService(typeof(IPedigreeService)) as IPedigreeService;
            r = sv?.GetCsvString(daten, page, rm);
            break;
          }
        case "TB100":
          {
            var pm = BlazorComponentBaseStatic.ReadFormularFormModel<TB100Model>(s, page, id);
            var sv = sp.GetService(typeof(IDiaryService)) as IDiaryService;
            var r2 = pm == null ? null : sv?.GetDiaryReport(daten, pm.GetSearchArray(), pm.Position2, pm.From, pm.To);
            if (r2 != null && r2.Ok && r2.Ergebnis != null)
            {
              var csv2 = string.Join(Environment.NewLine, r2.Ergebnis);
              r = new ServiceErgebnis<string>(csv2);
            }
            break;
          }
        case "TB200":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularTableModel<TableModelBase<TB200TableRowModel>>(s, page, id)?.ReadModel;
            var sv = sp.GetService(typeof(IDiaryService)) as IDiaryService;
            r = sv?.GetCsvString(daten, page, rm);
            break;
          }
        case "WP200":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularTableModel<TableModelBase<WP200TableRowModel>>(s, page, id)?.ReadModel;
            var sv = sp.GetService(typeof(IStockService)) as IStockService;
            r = sv?.GetCsvString(daten, page, rm);
            break;
          }
        case "WP250":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularTableModel<TableModelBase<WP250TableRowModel>>(s, page, id)?.ReadModel;
            var pm = BlazorComponentBaseStatic.ReadFormularFormModel<WP250Model>(s, page, id);
            var sv = sp.GetService(typeof(IStockService)) as IStockService;
            r = sv?.GetCsvString(daten, page, rm, pm?.Wertpapier, !(pm?.Auchinaktiv ?? false));
            break;
          }
        case "WP300":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularTableModel<TableModelBase<WP300TableRowModel>>(s, page, id)?.ReadModel;
            var sv = sp.GetService(typeof(IStockService)) as IStockService;
            r = sv?.GetCsvString(daten, page, rm);
            break;
          }
        case "WP400":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularTableModel<TableModelBase<WP400TableRowModel>>(s, page, id)?.ReadModel;
            var pm = BlazorComponentBaseStatic.ReadFormularFormModel<WP400Model>(s, page, id);
            var sv = sp.GetService(typeof(IStockService)) as IStockService;
            r = sv?.GetCsvString(daten, page, rm, pm?.Anlage);
            break;
          }
        case "WP500":
          {
            var rm = BlazorComponentBaseStatic.ReadFormularTableModel<TableModelBase<WP500TableRowModel>>(s, page, id)?.ReadModel;
            var pm = BlazorComponentBaseStatic.ReadFormularFormModel<WP500Model>(s, page, id);
            var sv = sp.GetService(typeof(IStockService)) as IStockService;
            r = sv?.GetCsvString(daten, page, rm, pm?.Wertpapier, false, pm?.Von, pm?.Bis);
            break;
          }
        default:
          break;
      }
      if (r != null && r.Ok && !string.IsNullOrEmpty(r.Ergebnis))
      {
        if (r.Ok && !string.IsNullOrEmpty(r.Ergebnis))
          return (r.Ergebnis, null);
        else
          fehler = r.GetErrors();
      }
    }
    return (null, fehler);
  }

  /// <summary>Daten für HTML-Dateien lesen.</summary>
  /// <param name="page">Betroffene Seite, z.B. "AG100".</param>
  /// <param name="id">Betroffene Formular-ID.</param>
  /// <param name="context">Betroffener HttpContext.</param>
  /// <param name="sp">Betroffener IServiceProvider.</param>
  /// <returns>Byte-Array oder null sowie Fehlermeldung.</returns>
  public static (byte[]? Wert, string? Fehler) GetHtml(string page, string id, HttpContext context, IServiceProvider sp)
  {
    var s = context?.Session;
    string? fehler = null;
    if (!string.IsNullOrEmpty(page) && !string.IsNullOrEmpty(id) && s != null)
    {
      page = page.ToUpper();
      var daten = new ServiceDaten(s.GetUserDaten());
      ServiceErgebnis<byte[]>? r = null;
      switch (page)
      {
        case "AD100":
        {
          var pm = BlazorComponentBaseStatic.ReadFormularFormModel<AD100Model>(s, "AD100", id);
          if (pm != null)
          {
            var sv = sp.GetService(typeof(IAddressService)) as IAddressService;
            r = sv?.GetAddressReport(daten);
          }
          break;
        }
        case "HH510BL":
        {
          var pm = BlazorComponentBaseStatic.ReadFormularFormModel<HH510Model>(s, "HH510", id);
          if (pm != null)
          {
            var sv = sp.GetService(typeof(IBudgetService)) as IBudgetService;
            r = sv?.GetAnnualReport(daten, pm.Von ?? daten.Heute, pm.Bis ?? daten.Heute, pm.Titel, pm.Eb, pm.Gv, pm.Sb);
          }
          break;
        }
        case "HH510KB":
        {
          var pm = BlazorComponentBaseStatic.ReadFormularFormModel<HH510Model>(s, "HH510", id);
          if (pm != null)
          {
            var sv = sp.GetService(typeof(IBudgetService)) as IBudgetService;
            r = sv?.GetCashReport(daten, pm.Von ?? daten.Heute, pm.Bis ?? daten.Heute, pm.Titel);
          }
          break;
        }
        case "SB220":
        {
          var pm = BlazorComponentBaseStatic.ReadFormularFormModel<SB220Model>(s, "SB220", id);
          if (pm != null)
          {
            var sv = sp.GetService(typeof(IPedigreeService)) as IPedigreeService;
            r = sv?.GetAncestorReport(daten, pm.Person, pm.Generation, pm.Geschwister, pm.Nachfahren, pm.Vorfahren);
          }
          break;
        }
        case "SB500":
        {
          var pm = BlazorComponentBaseStatic.ReadFormularFormModel<SB500Model>(s, "SB500", id);
          if (pm != null)
          {
            var sv = sp.GetService(typeof(IPedigreeService)) as IPedigreeService;
            var r1 = sv?.ExportAncestorList(daten, "ahnen.ged", pm.Name, pm.Filter);
            if (r1 != null)
            {
              r = new ServiceErgebnis<byte[]>();
              r.AddMeldungen(r1);
              if (r1.Ok && r1.Ergebnis != null)
              {
                var bytes = System.Text.Encoding.UTF8.GetBytes(string.Join(Konstanten.CrLf, r1.Ergebnis));
                r.Ergebnis = bytes;
              }
            }
          }
          break;
        }
        default:
          break;
      }
      if (r != null)
      {
        if (r.Ok && r.Ergebnis != null)
          return (r.Ergebnis, null);
        fehler = r.GetErrors();
      }
    }
    return (null, fehler);
  }
}
