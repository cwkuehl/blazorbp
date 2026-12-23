// <copyright file="SB200Model.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Models.Sb;

using System.ComponentModel.DataAnnotations;
using BlazorSpa.Core.Base;
using CSBP.Services.Apis.Models;
using CSBP.Services.Base;
using static BlazorSpa.Core.Base.DialogTypeEnum;

/// <summary>
/// Model-Klasse für das Formular SB200 Ahnen.
/// </summary>
[Serializable]
public class SB200Model : PageModelBase
{
  /// <summary>Holt oder setzt Name.</summary>
  [Display(Name = "_Name", Description = "Selektions-Name")]
  //// [Required(ErrorMessage = "Name muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Name darf maximal {1} Zeichen lang sein.")]
  public string? Name { get; set; }

  /// <summary>Holt oder setzt Vornamen.</summary>
  [Display(Name = "_Vornamen", Description = "Selektions-Vornamen")]
  //// [Required(ErrorMessage = "Vornamen muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Vornamen darf maximal {1} Zeichen lang sein.")]
  public string? Vorname { get; set; }

  /// <summary>Holt oder setzt filtern.</summary>
  [Display(Name = "filtern", Description = "Sollen die Ahnen nach dem Namen gefiltert werden?")]
  //// [Required(ErrorMessage = "filtern muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "filtern darf maximal {1} Zeichen lang sein.")]
  public bool Filtern { get; set; }

  /// <summary>Holt oder setzt Springe zu.</summary>
  [Display(Name = "Springe zu", Description = "")]
  //// [Required(ErrorMessage = "Springe zu muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Springe zu darf maximal {1} Zeichen lang sein.")]
  public string? Springen0 { get; set; }

  /// <summary>Holt oder setzt Name.</summary>
  [Display(Name = "Name", Description = "Springe zu nächstem passenden Namen")]
  //// [Required(ErrorMessage = "Name muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Name darf maximal {1} Zeichen lang sein.")]
  public string? SpName { get; set; }

  /// <summary>Holt oder setzt Vater.</summary>
  [Display(Name = "Vater", Description = "Springe zum Vater")]
  //// [Required(ErrorMessage = "Vater muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Vater darf maximal {1} Zeichen lang sein.")]
  public string? SpVater { get; set; }

  /// <summary>Holt oder setzt Mutter.</summary>
  [Display(Name = "Mutter", Description = "Springe zur Mutter")]
  //// [Required(ErrorMessage = "Mutter muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Mutter darf maximal {1} Zeichen lang sein.")]
  public string? SpMutter { get; set; }

  /// <summary>Holt oder setzt 1. Kind.</summary>
  [Display(Name = "1. Kind", Description = "Springe zum 1. Kind")]
  //// [Required(ErrorMessage = "1. Kind muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "1. Kind darf maximal {1} Zeichen lang sein.")]
  public string? SpKind { get; set; }

  /// <summary>Holt oder setzt Ehegatte.</summary>
  [Display(Name = "Ehegatte", Description = "Springe zum nächsten Ehegatten")]
  //// [Required(ErrorMessage = "Ehegatte muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Ehegatte darf maximal {1} Zeichen lang sein.")]
  public string? SpEhegatte { get; set; }

  /// <summary>Holt oder setzt Geschwister.</summary>
  [Display(Name = "Geschwister", Description = "Springe zum nächsten Geschwister")]
  //// [Required(ErrorMessage = "Geschwister muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Geschwister darf maximal {1} Zeichen lang sein.")]
  public string? SpGeschwister { get; set; }

  /// <summary>Holt oder setzt Familie.</summary>
  [Display(Name = "Familie", Description = "Springe zur Familie")]
  //// [Required(ErrorMessage = "Familie muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Familie darf maximal {1} Zeichen lang sein.")]
  public string? SpFamilie { get; set; }

  /// <summary>Holt oder setzt Familien-Kind.</summary>
  [Display(Name = "Familien-Kind", Description = "Springe zum Familien-Kind")]
  //// [Required(ErrorMessage = "Familien-Kind muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Familien-Kind darf maximal {1} Zeichen lang sein.")]
  public string? SpFamilienKind { get; set; }

  /// <summary>Holt oder setzt Action.print.</summary>
  [Display(Name = "Action.print", Description = "Action.print")]
  public string? Print { get; set; }

  /// <summary>Holt oder setzt Importieren und Exportieren.</summary>
  [Display(Name = "Importieren und Exportieren", Description = "Importieren und Exportieren")]
  public string? Floppy { get; set; }

  /// <summary>Holt oder setzt Aktualisieren.</summary>
  [Display(Name = "Aktualisieren", Description = "Aktualisieren")]
  public string? Refresh { get; set; }

  /// <summary>Holt oder setzt Schließen.</summary>
  [Display(Name = "Schließen", Description = "Schließen")]
  public string? Schliessen { get; set; }

  /// <summary>Setzt die Werte und Modi für das Model.</summary>
  /// <param name="mode">Betroffener Modus.</param>
  public void SetMhrf(DialogTypeEnum mode)
  {
    if (mode == New || mode == Copy)
    {
      Name = "";
      Vorname = "";
    }
    // TODO SetMandatoryHiddenReadonly(nameof(Nummer), true, false, true, false);
    // SetMandatoryHiddenReadonly(nameof(Thema), true, false, mode == Delete, mode == New);
    // SetMandatoryHiddenReadonly(nameof(Ahnen), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Name), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Vorname), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Filtern), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Springen0), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(SpName), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(SpVater), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(SpMutter), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(SpKind), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(SpEhegatte), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(SpGeschwister), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(SpFamilie), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(SpFamilienKind), false, false, mode == Delete, false);

    // SetMandatoryHiddenReadonly(nameof(Angelegt), false, mode == New || mode == Copy, true);
    // SetMandatoryHiddenReadonly(nameof(Geaendert), false, mode == New || mode == Copy, true);
    // SetMandatoryHiddenReadonly(nameof(Ok), false, false, false, mode == Delete);
    SetMandatoryHiddenReadonly(nameof(Print), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Floppy), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Refresh), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Schliessen), false, false, false, false);
  }
}
