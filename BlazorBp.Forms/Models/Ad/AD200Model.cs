// <copyright file="AD200Model.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Models.Ad;

using System.ComponentModel.DataAnnotations;
using BlazorSpa.Core.Base;
using static BlazorSpa.Core.Base.DialogTypeEnum;

/// <summary>
/// Model-Klasse für das Formular AD200 Adressen-Schnittstelle.
/// </summary>
[Serializable]
public class AD200Model : PageModelBase
{
  /// <summary>Holt oder setzt Vorhandene Daten löschen.</summary>
  [Display(Name = "Vorhandene Daten löschen", Description = "Vorhandene Adressen vor dem Import löschen")]
  public bool Loeschen { get; set; }

  /// <summary>Holt oder setzt Export.</summary>
  [Display(Name = "Exp_ort", Description = "Export der Adressen in Datei")]
  public string? Export { get; set; }

  /// <summary>Holt oder setzt Import.</summary>
  [Display(Name = "_Import", Description = "Import der Adressen aus einer Datei")]
  public string? Importieren { get; set; }

  /// <summary>Holt oder setzt Abbrechen.</summary>
  [Display(Name = "Abbre_chen", Description = "Dialog ohne Speichern schließen")]
  public string? Abbrechen { get; set; }

  /// <summary>Setzt die Werte und Modi für das Model.</summary>
  /// <param name="mode">Betroffener Modus.</param>
  public void SetMhrf(DialogTypeEnum mode)
  {
    if (mode == New)
    {
      Loeschen = false;
    }
    SetMandatoryHiddenReadonly(nameof(Loeschen), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Export), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Importieren), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Abbrechen), false, false, false, false);
  }
}
