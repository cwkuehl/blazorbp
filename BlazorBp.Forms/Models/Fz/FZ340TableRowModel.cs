// <copyright file="FZ340TableRowModel.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Models.Fz;

using System.ComponentModel.DataAnnotations;
using BlazorSpa.Core.Base;
using CSBP.Services.Apis.Models;
using CSBP.Services.Base;
using static BlazorSpa.Core.Base.DialogTypeEnum;

/// <summary>
/// TodoModel-Klasse für Formular FZ340 Bücher.
/// TODO Durch passendes Model ersetzen und löschen.
/// </summary>
[Serializable]
public class FZ340TodoModel
{
  /// <summary>Holt oder setzt Nr.</summary>
  [Display(Name = "Nr.", Description = "Nummer")]
  public string? Nummer { get; set; }

  /// <summary>Holt oder setzt die Spalte Titel.</summary>
  public string? Titel { get; set; }

  /// <summary>Holt oder setzt die Spalte Untertitel.</summary>
  public string? Untertitel { get; set; }

  /// <summary>Holt oder setzt die Spalte Autor.</summary>
  public string? Autor { get; set; }

  /// <summary>Holt oder setzt die Spalte Neuer Autor.</summary>
  public string? Autorneu { get; set; }

  /// <summary>Holt oder setzt die Spalte Serie.</summary>
  public string? Serie { get; set; }

  /// <summary>Holt oder setzt die Spalte Neue Serie.</summary>
  public string? Serieneu { get; set; }

  /// <summary>Holt oder setzt die Spalte Seriennummer.</summary>
  public string? Seriennummer { get; set; }

  /// <summary>Holt oder setzt die Spalte Seiten.</summary>
  public string? Seiten { get; set; }

  /// <summary>Holt oder setzt die Spalte Sprache.</summary>
  public string? Sprache0 { get; set; }

  /// <summary>Holt oder setzt die Spalte Deutsch.</summary>
  public string? Sprache1 { get; set; }

  /// <summary>Holt oder setzt die Spalte Englisch.</summary>
  public string? Sprache2 { get; set; }

  /// <summary>Holt oder setzt die Spalte Französisch.</summary>
  public string? Sprache3 { get; set; }

  /// <summary>Holt oder setzt die Spalte Andere.</summary>
  public string? Sprache4 { get; set; }

  /// <summary>Holt oder setzt die Spalte Besitz.</summary>
  public string? Besitz { get; set; }

  /// <summary>Holt oder setzt die Spalte Lesedatum.</summary>
  public string? Lesedatum { get; set; }

  /// <summary>Holt oder setzt die Spalte Hördatum.</summary>
  public string? Hoerdatum { get; set; }

  /// <summary>Holt oder setzt die Spalte Notiz.</summary>
  public string? Notiz { get; set; }

  /// <summary>Holt oder setzt die Spalte Angelegt_Am.</summary>
  public DateTime? Angelegt_Am { get; set; }

  /// <summary>Holt oder setzt die Spalte Angelegt_Von.</summary>
  public string? Angelegt_Von { get; set; }

  /// <summary>Holt oder setzt die Spalte Geaendert_Am.</summary>
  public DateTime? Geaendert_Am { get; set; }

  /// <summary>Holt oder setzt die Spalte Geaendert_Von.</summary>
  public string? Geaendert_Von { get; set; }
}

/// <summary>
/// Model-Klasse für eine Zeile in der Tabelle von Formular FZ340 Bücher.
/// </summary>
[Serializable]
public class FZ340TableRowModel : TableRowModelBase
{
  /// <summary>Holt oder setzt Nr.</summary>
  [Display(Name = "Nr.", Description = "Nummer")]
  public string? Nummer
  {
    get { return Id; } set { Id = value; }
  }

  /// <summary>Holt oder setzt Titel.</summary>
  [Display(Name = "_Titel", Description = "Buchtitel")]
  public string? Titel { get; set; }

  /// <summary>Holt oder setzt Untertitel.</summary>
  [Display(Name = "_Untertitel", Description = "Buchuntertitel")]
  public string? Untertitel { get; set; }

  /// <summary>Holt oder setzt Autor.</summary>
  [Display(Name = "_Autor", Description = "Buchautor")]
  public string? Autor { get; set; }

  /// <summary>Holt oder setzt Neuer Autor.</summary>
  [Display(Name = "N_euer Autor", Description = "Neuen Autor erfassen")]
  public string? Autorneu { get; set; }

  /// <summary>Holt oder setzt Serie.</summary>
  [Display(Name = "_Serie", Description = "Buchserie")]
  public string? Serie { get; set; }

  /// <summary>Holt oder setzt Neue Serie.</summary>
  [Display(Name = "Ne_ue Serie", Description = "Neue Serie erfassen")]
  public string? Serieneu { get; set; }

  /// <summary>Holt oder setzt Seriennummer.</summary>
  [Display(Name = "Seriennummer", Description = "Nr. innerhalb der Serie")]
  //// [Required(ErrorMessage = "Seriennummer muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Seriennummer darf maximal {1} Zeichen lang sein.")]
  public string? Seriennummer { get; set; }

  /// <summary>Holt oder setzt Seiten.</summary>
  [Display(Name = "Seiten", Description = "Anzahl der Seiten")]
  //// [Required(ErrorMessage = "Seiten muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Seiten darf maximal {1} Zeichen lang sein.")]
  public string? Seiten { get; set; }

  /// <summary>Holt oder setzt Sprache.</summary>
  [Display(Name = "Spr_ache", Description = "")]
  //// [Required(ErrorMessage = "Sprache muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Sprache darf maximal {1} Zeichen lang sein.")]
  public string? Sprache0 { get; set; }

  /// <summary>Holt oder setzt Deutsch.</summary>
  [Display(Name = "Deutsch", Description = "Deutsch")]
  //// [Required(ErrorMessage = "Deutsch muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Deutsch darf maximal {1} Zeichen lang sein.")]
  public string? Sprache1 { get; set; }

  /// <summary>Holt oder setzt Englisch.</summary>
  [Display(Name = "Englisch", Description = "Englisch")]
  //// [Required(ErrorMessage = "Englisch muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Englisch darf maximal {1} Zeichen lang sein.")]
  public string? Sprache2 { get; set; }

  /// <summary>Holt oder setzt Französisch.</summary>
  [Display(Name = "Französisch", Description = "Französisch")]
  //// [Required(ErrorMessage = "Französisch muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Französisch darf maximal {1} Zeichen lang sein.")]
  public string? Sprache3 { get; set; }

  /// <summary>Holt oder setzt Andere.</summary>
  [Display(Name = "Andere", Description = "Andere Sprache")]
  //// [Required(ErrorMessage = "Andere muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Andere darf maximal {1} Zeichen lang sein.")]
  public string? Sprache4 { get; set; }

  /// <summary>Holt oder setzt Besitz.</summary>
  [Display(Name = "_Besitz", Description = "Gehört Ihnen das Buch?")]
  //// [Required(ErrorMessage = "Besitz muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Besitz darf maximal {1} Zeichen lang sein.")]
  public string? Besitz { get; set; }

  /// <summary>Holt oder setzt Lesedatum.</summary>
  [Display(Name = "_Lesedatum", Description = "")]
  //// [Required(ErrorMessage = "Lesedatum muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Lesedatum darf maximal {1} Zeichen lang sein.")]
  public string? Lesedatum { get; set; }

  /// <summary>Holt oder setzt Hördatum.</summary>
  [Display(Name = "_Hördatum", Description = "")]
  //// [Required(ErrorMessage = "Hördatum muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Hördatum darf maximal {1} Zeichen lang sein.")]
  public string? Hoerdatum { get; set; }

  /// <summary>Holt oder setzt Notiz.</summary>
  [Display(Name = "Notiz", Description = "")]
  //// [Required(ErrorMessage = "Notiz muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Notiz darf maximal {1} Zeichen lang sein.")]
  public string? Notiz { get; set; }

  /// <summary>Holt oder setzt Angelegt am.</summary>
  [Display(Name = "Angelegt am", Description = "Der Zeitpunkt der Anlage")]
  //// [Required(ErrorMessage = "Angelegt am muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Angelegt am darf maximal {1} Zeichen lang sein.")]
  public DateTime? AngelegtAm { get; set; }

  /// <summary>Holt oder setzt Angelegt von.</summary>
  [Display(Name = "Angelegt von", Description = "Die Benutzer-ID der Anlage")]
  //// [Required(ErrorMessage = "Angelegt von muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Angelegt von darf maximal {1} Zeichen lang sein.")]
  public string? AngelegtVon { get; set; }

  /// <summary>Holt oder setzt Geändert am.</summary>
  [Display(Name = "Geändert am", Description = "Der Zeitpunkt der letzten Änderung")]
  //// [Required(ErrorMessage = "Geändert am muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Geändert am darf maximal {1} Zeichen lang sein.")]
  public DateTime? GeaendertAm { get; set; }

  /// <summary>Holt oder setzt Geändert von.</summary>
  [Display(Name = "Geändert von", Description = "Die Benutzer-ID der letzten Änderung")]
  //// [Required(ErrorMessage = "Geändert von muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Geändert von darf maximal {1} Zeichen lang sein.")]
  public string? GeaendertVon { get; set; }

  /// <summary>Kopiert die Werte in ein Model.</summary>
  /// <param name="daten">Service-Daten für den Datenbankzugriff.</param>
  /// <returns>Das kopierte Model.</returns>
  public FZ340TodoModel To(ServiceDaten daten)
  {
    return new FZ340TodoModel
    {
      // TODO Mandant_Nr = daten.MandantNr,
      Nummer = Nummer,
      Titel = Titel,
      Untertitel = Untertitel,
      Autor = Autor,
      Autorneu = Autorneu,
      Serie = Serie,
      Serieneu = Serieneu,
      Seriennummer = Seriennummer,
      Seiten = Seiten,
      Sprache0 = Sprache0,
      Sprache1 = Sprache1,
      Sprache2 = Sprache2,
      Sprache3 = Sprache3,
      Sprache4 = Sprache4,
      Besitz = Besitz,
      Lesedatum = Lesedatum,
      Hoerdatum = Hoerdatum,
      Notiz = Notiz,
      Angelegt_Am = AngelegtAm,
      Angelegt_Von = AngelegtVon,
      Geaendert_Am = GeaendertAm,
      Geaendert_Von = GeaendertVon,
    };
  }

  /// <summary>Kopiert die Werte aus einem Model.</summary>
  /// <param name="m">Zu kopierendes Model.</param>
  /// <returns>Das kopierte Model.</returns>
  public static FZ340TableRowModel From(FZ340TodoModel m)
  {
    return new FZ340TableRowModel
    {
      Nummer = m.Nummer,
      Titel = m.Titel,
      Untertitel = m.Untertitel,
      Autor = m.Autor,
      Autorneu = m.Autorneu,
      Serie = m.Serie,
      Serieneu = m.Serieneu,
      Seriennummer = m.Seriennummer,
      Seiten = m.Seiten,
      Sprache0 = m.Sprache0,
      Sprache1 = m.Sprache1,
      Sprache2 = m.Sprache2,
      Sprache3 = m.Sprache3,
      Sprache4 = m.Sprache4,
      Besitz = m.Besitz,
      Lesedatum = m.Lesedatum,
      Hoerdatum = m.Hoerdatum,
      Notiz = m.Notiz,
      AngelegtAm = m.Angelegt_Am,
      AngelegtVon = m.Angelegt_Von,
      GeaendertAm = m.Geaendert_Am,
      GeaendertVon = m.Geaendert_Von,
    };
  }
}
