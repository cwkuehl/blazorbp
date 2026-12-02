// <copyright file="WP200Model.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Models.Wp;

using System.ComponentModel.DataAnnotations;
using BlazorSpa.Core.Base;
using BlazorSpa.Core.Models;
using CSBP.Services.Base;
using static BlazorSpa.Core.Base.DialogTypeEnum;

/// <summary>
/// Model-Klasse für das Formular WP200 Wertpapiere.
/// </summary>
[Serializable]
public class WP200Model : PageModelBase
{
  /// <summary>Holt oder setzt Muster.</summary>
  [Display(Name = "_Muster", Description = "Zu suchendes Muster")]
  public string? Muster { get; set; }

  /// <summary>Holt oder setzt auch inaktive.</summary>
  [Display(Name = "auch inaktive", Description = "Sollen auch inaktive Wertpapiere angezeigt werden?")]
  public bool Auchinaktiv { get; set; }

  /// <summary>Holt oder setzt Bis.</summary>
  [Display(Name = "B_is", Description = "Datum bis")]
  [Required(ErrorMessage = "Bis muss angegeben werden.")]
  public DateTime? Bis { get; set; }

  /// <summary>Holt oder setzt die Auswahlliste von Konfiguration.</summary>
  public List<ListItem>? AuswahlKonfiguration { get; set; } = default!;

  /// <summary>Holt oder setzt Konfiguration.</summary>
  [Display(Name = "_Konfiguration", Description = "Konfiguration für Bewertung festlegen")]
  [Required(ErrorMessage = "Konfiguration muss angegeben werden.")]
  public string? Konfiguration { get; set; }

  /// <summary>Holt oder setzt Bewertungen berechnen.</summary>
  [Display(Name = "Bewertungen berechnen", Description = "Soll die Bewertung für jedes aktive Wertpapier berechnet werden?")]
  public string? Berechnen { get; set; }

  /// <summary>Holt oder setzt Status.</summary>
  [Display(Name = "Status", Description = "Status der Berechnung")]
  public string? Status { get; set; }

  /// <summary>Holt oder setzt Chart.</summary>
  [Display(Name = "Chart", Description = "Chart zum ausgewählten Wertpapier anzeigen")]
  public string? Chart { get; set; }

  /// <summary>Holt oder setzt Importieren und Exportieren.</summary>
  [Display(Name = "Importieren und Exportieren", Description = "Importieren und Exportieren")]
  //// [Required(ErrorMessage = "Importieren und Exportieren muss angegeben werden.")]
  public string? Floppy { get; set; }

  /// <summary>Holt oder setzt Aktualisieren.</summary>
  [Display(Name = "Aktualisieren", Description = "Aktualisieren")]
  //// [Required(ErrorMessage = "Aktualisieren muss angegeben werden.")]
  public string? Refresh { get; set; }

  /// <summary>Holt oder setzt Schließen.</summary>
  [Display(Name = "Schließen", Description = "Schließen")]
  public string? Schliessen { get; set; }

  /// <summary>Setzt die Werte und Modi für das Model.</summary>
  /// <param name="mode">Betroffener Modus.</param>
  /// <param name="daten">Service-Daten für den Datenbankzugriff.</param>
  public void SetMhrf(DialogTypeEnum mode, ServiceDaten daten)
  {
    if (mode == New || mode == Copy)
    {
      Muster = "%%";
      Bis = daten.Heute;
    }
    if (mode == New)
    {
      Auchinaktiv = false;
    }
    SetMandatoryHiddenReadonly(nameof(Muster), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Auchinaktiv), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Bis), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Konfiguration), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Berechnen), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Status), false, false, true, false);
    SetMandatoryHiddenReadonly(nameof(Chart), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Floppy), false, true, false, false);
    SetMandatoryHiddenReadonly(nameof(Refresh), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Schliessen), false, false, false, false);
  }
}
