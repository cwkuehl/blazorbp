// <copyright file="SB310Model.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Models.Sb;

using System.ComponentModel.DataAnnotations;
using BlazorSpa.Core.Base;
using BlazorSpa.Core.Models;
using CSBP.Services.Apis.Models;
using CSBP.Services.Base;
using static BlazorSpa.Core.Base.DialogTypeEnum;

/// <summary>
/// Model-Klasse für das nicht modale Formular SB310 Familien.
/// </summary>
[Serializable]
public class SB310Model : PageModelBase
{
  /// <summary>Holt oder setzt Nr..</summary>
  [Display(Name = "Nr.", Description = "Familien-Nr.")]
  public string? Nummer { get; set; }

  /// <summary>Holt oder setzt die Auswahlliste von Vater.</summary>
  public List<ListItem>? AuswahlVater { get; set; } = default!;

  /// <summary>Holt oder setzt Vater.</summary>
  [Display(Name = "_Vater", Description = "Vater")]
  public string? Vater { get; set; }

  /// <summary>Holt oder setzt die Auswahlliste von Mutter.</summary>
  public List<ListItem>? AuswahlMutter { get; set; } = default!;

  /// <summary>Holt oder setzt Mutter.</summary>
  [Display(Name = "_Mutter", Description = "Mutter")]
  public string? Mutter { get; set; }

  /// <summary>Holt oder setzt Geheiratet.</summary>
  [Display(Name = "Geheiratet", Description = "Hochzeitsdatum")]
  [MaxLength(50, ErrorMessage = "Geheiratet darf maximal {1} Zeichen lang sein.")]
  public string? Heiratsdatum { get; set; }

  /// <summary>Holt oder setzt in.</summary>
  [Display(Name = "i_n", Description = "Hochzeitsort")]
  [MaxLength(120, ErrorMessage = "in darf maximal {1} Zeichen lang sein.")]
  public string? Heiratsort { get; set; }

  /// <summary>Holt oder setzt Bemerkung.</summary>
  [Display(Name = "_Bemerkung", Description = "")]
  [MaxLength(25500, ErrorMessage = "Bemerkung darf maximal {1} Zeichen lang sein.")]
  public string? Heiratsbem { get; set; }

  /// <summary>Holt oder setzt Angelegt.</summary>
  [Display(Name = "Angelegt", Description = "Datum, Uhrzeit und Benutzer, der die Daten angelegt hat")]
  public string? Angelegt { get; set; }

  /// <summary>Holt oder setzt Geändert.</summary>
  [Display(Name = "Geändert", Description = "Datum, Uhrzeit und Benutzer, der die Daten geändert hat")]
  public string? Geaendert { get; set; }

  /// <summary>Holt oder setzt die Auswahlliste von Kinder.</summary>
  public List<ListItem>? AuswahlKinder { get; set; } = default!;

  /// <summary>Holt oder setzt Kinder.</summary>
  [Display(Name = "_Kinder", Description = "Familien-Kinder")]
  public string? Kinder { get; set; }

  /// <summary>Holt oder setzt die Auswahlliste von Kind.</summary>
  public List<ListItem>? AuswahlKind { get; set; } = default!;

  /// <summary>Holt oder setzt Kind.</summary>
  [Display(Name = "K_ind", Description = "Kind zum Hinzufügen")]
  public string? Kind { get; set; }

  /// <summary>Holt oder setzt OK.</summary>
  [Display(Name = "_OK", Description = "Dialog mit Speichern schließen")]
  public string? Ok { get; set; }

  /// <summary>Holt oder setzt Hinzufügen.</summary>
  [Display(Name = "_Hinzufügen", Description = "Kind zur Familie hinzufügen")]
  public string? Hinzufuegen { get; set; }

  /// <summary>Holt oder setzt Entfernen.</summary>
  [Display(Name = "_Entfernen", Description = "Ausgewähltes Kind aus Familie entfernen")]
  public string? Entfernen { get; set; }

  /// <summary>Holt oder setzt Abbrechen.</summary>
  [Display(Name = "Abbre_chen", Description = "Dialog ohne Speichern schließen")]
  public string? Abbrechen { get; set; }

  /// <summary>Kopiert die Werte aus einem Model.</summary>
  /// <param name="m">Zu kopierendes Model.</param>
  public void From(SbFamilie m)
  {
    Nummer = m.Uid;
    Vater = m.Mann_Uid;
    Mutter = m.Frau_Uid;
    Heiratsdatum = m.Marriagedate;
    Heiratsort = m.Marriageplace;
    Heiratsbem = m.Marriagememo;
    Angelegt = ModelBase.FormatDateOf(m.Angelegt_Am, m.Angelegt_Von);
    Geaendert = ModelBase.FormatDateOf(m.Geaendert_Am, m.Geaendert_Von);
  }

  /// <summary>Kopiert die Werte in ein Model.</summary>
  /// <param name="daten">Service-Daten für den Datenbankzugriff.</param>
  /// <returns>Das kopierte Model.</returns>
  public SbFamilie To(ServiceDaten daten)
  {
    var v = new SbFamilie
    {
      Mandant_Nr = daten.MandantNr,
      Uid = Nummer,
      Mann_Uid = Vater,
      Frau_Uid = Mutter,
      Marriagedate = Heiratsdatum,
      Marriageplace = Heiratsort,
      Marriagememo = Heiratsbem,
    };
    return v;
  }

  /// <summary>Setzt die Werte und Modi für das Model.</summary>
  /// <param name="mode">Betroffener Modus.</param>
  public void SetMhrf(DialogTypeEnum mode)
  {
    if (mode == New || mode == Copy)
    {
      Nummer = "";
    }
    SetMandatoryHiddenReadonly(nameof(Nummer), false, false, true, false);
    SetMandatoryHiddenReadonly(nameof(Vater), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Mutter), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Heiratsdatum), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Heiratsort), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Heiratsbem), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Angelegt), false, mode == New || mode == Copy, true);
    SetMandatoryHiddenReadonly(nameof(Geaendert), false, mode == New || mode == Copy, true);
    SetMandatoryHiddenReadonly(nameof(Kinder), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Kind), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Ok), false, false, false, mode == Delete);
    SetMandatoryHiddenReadonly(nameof(Hinzufuegen), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Entfernen), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Abbrechen), false, false, mode == Delete, false);
  }
}
