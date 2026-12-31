// <copyright file="SB500Model.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Models.Sb;

using System.ComponentModel.DataAnnotations;
using BlazorSpa.Core.Base;
using static BlazorSpa.Core.Base.DialogTypeEnum;

/// <summary>
/// Model-Klasse für das Formular SB500 GEDCOM-Schnittstelle.
/// </summary>
[Serializable]
public class SB500Model : PageModelBase
{
  /// <summary>Holt oder setzt Stammbaum-Name.</summary>
  [Display(Name = "Stammbaum-_Name", Description = "Name für den Stammbaum")]
  [Required(ErrorMessage = "Stammbaum-Name muss angegeben werden.")]
  [MaxLength(255, ErrorMessage = "Stammbaum-Name darf maximal {1} Zeichen lang sein.")]
  public string? Name { get; set; }

  /// <summary>Holt oder setzt Filter.</summary>
  [Display(Name = "Filter", Description = "Filter für die Ahnen (tot|death|status1)(<|<=|=|>=|>)integer")]
  [MaxLength(255, ErrorMessage = "Filter darf maximal {1} Zeichen lang sein.")]
  public string? Filter { get; set; }

  /// <summary>Holt oder setzt Export.</summary>
  [Display(Name = "Exp_ort", Description = "Export des Stammbaums in ged-Datei")]
  public string? Export { get; set; }

  /// <summary>Holt oder setzt Import.</summary>
  [Display(Name = "_Import", Description = "Import des Stammbaums aus einer ged-Datei")]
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
      // Thema = null;
    }
    SetMandatoryHiddenReadonly(nameof(Name), true, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Filter), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Importieren), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Export), false, false, false, mode == Delete);
    SetMandatoryHiddenReadonly(nameof(Abbrechen), false, false, false, false);
  }
}
