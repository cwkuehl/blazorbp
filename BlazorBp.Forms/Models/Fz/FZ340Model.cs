// <copyright file="FZ340Model.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Models.Fz;

using System.ComponentModel.DataAnnotations;
using BlazorSpa.Core.Base;
using BlazorSpa.Core.Models;
using static BlazorSpa.Core.Base.DialogTypeEnum;

/// <summary>
/// Model-Klasse für das Formular FZ340 Bücher.
/// </summary>
[Serializable]
public class FZ340Model : PageModelBase
{
  /// <summary>Holt oder setzt die Auswahlliste von Autor.</summary>
  public List<ListItem>? AuswahlAutor { get; set; } = default!;

  /// <summary>Holt oder setzt Autor.</summary>
  [Display(Name = "_Autor", Description = "Selektions-Buchautor")]
  public string? Autor { get; set; }

  /// <summary>Holt oder setzt die Auswahlliste von Serie.</summary>
  public List<ListItem>? AuswahlSerie { get; set; } = default!;

  /// <summary>Holt oder setzt Serie.</summary>
  [Display(Name = "_Serie", Description = "Selektions-Serie")]
  public string? Serie { get; set; }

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
      Autor = null;
      Serie = null;
    }
    SetMandatoryHiddenReadonly(nameof(Autor), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Serie), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Refresh), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Schliessen), false, false, false, false);
  }
}
