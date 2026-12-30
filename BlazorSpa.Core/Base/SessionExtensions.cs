// <copyright file="SessionExtensions.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorSpa.Core.Base;

using System.Text.Json;
using BlazorSpa.Base.Models;
using Microsoft.AspNetCore.Http;

/// <summary>Zugriffe auf die Session-Daten.</summary>
public static class SessionExtensions
{
  /// <summary>Trenner für Formular-Parameter in der Session.</summary>
  private const char FormParameterTrenner = '+';

  /// <summary>Lesen eines JSON-Objekts aus der Session.</summary>
  /// <typeparam name="T">Typ des JSON-Objekts.</typeparam>
  /// <param name="session">Betroffene Session.</param>
  /// <param name="key">Betroffener Schlüssel.</param>
  /// <returns>JSON-Objekt oder null.</returns>
  public static T? GetObjectFromJson<T>(this ISession session, string key)
  {
    var value = session.GetString(key);
    return value == null ? default(T) : JsonSerializer.Deserialize<T>(value);
  }

  /// <summary>Speichert ein Objekt als JSON in der Session.</summary>
  /// <param name="session">Betroffene Session.</param>
  /// <param name="key">Betroffener Schlüssel.</param>
  /// <param name="value">Betroffener Wert.</param>
  public static void SetObjectAsJson(this ISession session, string key, object? value)
  {
    if (value != null)
      session.SetString(key, JsonSerializer.Serialize(value));
  }

  /// <summary>Lesen eines Boolean-Wertes aus der Session.</summary>
  /// <param name="session">Betroffene Session.</param>
  /// <param name="key">Betroffener Schlüssel.</param>
  /// <returns>Boolean-Wert oder null.</returns>
  public static bool? GetBoolean(this ISession session, string key)
  {
    var data = session.Get(key);
    if (data == null)
    {
      return null;
    }
    return BitConverter.ToBoolean(data, 0);
  }

  /// <summary>Speichern eines Boolean-Wertes in der Session.</summary>
  /// <param name="session">Betroffene Session.</param>
  /// <param name="key">Betroffener Schlüssel.</param>
  /// <param name="value">Betroffener Wert.</param>
  public static void SetBoolean(this ISession session, string key, bool value)
  {
    session.Set(key, BitConverter.GetBytes(value));
  }

  // public static Header? GetHeader(this ISession session)
  // {
  //   var key = typeof(Header).FullName ?? "";
  //   var data = session.GetObjectFromJson<Header>(key);
  //   return data;
  // }

  // public static void SetHeader(this ISession session, Header value)
  // {
  //   var key = typeof(Header).FullName ?? "";
  //   if (value == null)
  //     session.Remove(key);
  //   else
  //     session.SetObjectAsJson(key, value);
  // }

  /// <summary>Lesen der User-Daten in der Session.</summary>
  /// <param name="session">Betroffene Session.</param>
  /// <returns>User-Daten oder null.</returns>
  public static UserDaten? GetUserDaten(this ISession session)
  {
    var key = typeof(UserDaten).FullName ?? "";
    var data = session.GetObjectFromJson<UserDaten>(key);
    return data;
  }

  /// <summary>Speichern der User-Daten in der Session.</summary>
  /// <param name="session">Betroffene Session.</param>
  /// <param name="value">Betroffener Wert.</param>
  public static void SetUserDaten(this ISession session, UserDaten? value)
  {
    var key = typeof(UserDaten).FullName ?? "";
    if (value == null)
      session.Remove(key);
    else
      session.SetObjectAsJson(key, value);
  }

  /// <summary>Lesen des Formular-Zustands in der Session.</summary>
  /// <param name="session">Betroffene Session.</param>
  /// <returns>Formular-Zustand oder null.</returns>
  public static FormularZustand? GetFormState(this ISession session)
  {
    var key = typeof(FormularZustand).FullName ?? "";
    var data = session.GetObjectFromJson<FormularZustand>(key);
    return data;
  }

  /// <summary>Speichern des Formular-Zustands in der Session.</summary>
  /// <param name="session">Betroffene Session.</param>
  /// <param name="value">Betroffener Wert.</param>
  public static void SetFormState(this ISession session, FormularZustand? value)
  {
    var key = typeof(FormularZustand).FullName ?? "";
    if (value == null)
      session.Remove(key);
    else
      session.SetObjectAsJson(key, value);
  }

  /// <summary>Lesen der Formular-Daten in der Session.</summary>
  /// <param name="session">Betroffene Session.</param>
  /// <returns>Formular-Daten oder null.</returns>
  public static FormData? GetFormData(this ISession session)
  {
    var key = typeof(FormData).FullName ?? "";
    var data = session.GetObjectFromJson<FormData>(key);
    return data;
  }

  /// <summary>Speichern der Formular-Daten in der Session.</summary>
  /// <param name="session">Betroffene Session.</param>
  /// <param name="value">Betroffener Wert.</param>
  public static void SetFormData(this ISession session, FormData? value)
  {
    var key = typeof(FormData).FullName ?? "";
    if (value == null)
      session.Remove(key);
    else
      session.SetObjectAsJson(key, value);
  }

  /// <summary>
  /// Entfernen der Modelle eine Formular-Instanz.
  /// </summary>
  /// <param name="session">Betroffene Session.</param>
  public static void RemoveAllModels(this ISession session)
  {
    foreach (var key in session.Keys)
    {
      if (key.Contains($".Form.") || key.Contains($".Table."))
        session.Remove(key);
    }
  }

  /// <summary>
  /// Erzeugt einen String aus einem Array von Formular-Parametern, die in der Session gespeichert werden sollen.
  /// </summary>
  /// <param name="arr">Betroffenes Array von Formular-Parametern.</param>
  /// <returns>String mit den Formular-Parametern.</returns>
  public static string JoinFormParameter(string?[] arr)
  {
    return $"P{string.Join(FormParameterTrenner, arr)}";
  }

  /// <summary>Speichern der Parameter für einen Formular-Aufruf in der Session.</summary>
  /// <param name="session">Betroffene Session.</param>
  /// <param name="value">Betroffener Wert.</param>
  /// <param name="arr">Array mit Parametern als String-Array.</param>
  public static void SetFormParameter(this ISession session, string? value, string?[]? arr = null)
  {
    var key = "FormParameter";
    if (value == null && arr != null)
      value = string.Join(FormParameterTrenner, arr);
    if (value == null)
      session.Remove(key);
    else
      session.SetString(key, value);
  }

  /// <summary>Lesen der Parameter für einen Formular-Aufruf in der Session.</summary>
  /// <param name="session">Betroffene Session.</param>
  /// <returns>Parameter für das Formular als Array oder null.</returns>
  public static string?[] GetFormParameter(this ISession session)
  {
    var key = "FormParameter";
    var param = session.GetString(key);
    if (param == null)
      return [];
    return param.Split(FormParameterTrenner);
  }

  /// <summary>
  /// Aktualisierung der des nächsten Formulars, z.B. nach Schließen eines Formulars.
  /// </summary>
  /// <param name="session">Betroffene Session.</param>
  /// <param name="refresh">True, wenn das nächste Formular, z.B. die Tabelle, aktualisiert werden soll, sonst false.</param>
  public static void SetFormRefresh(this ISession session, bool refresh = true)
  {
    var key = "FormRefresh";
    session.SetBoolean(key, refresh);
  }

  /// <summary>Prüft, ob das nächste Formular, z.B. die Tabelle, aktualisiert werden soll.</summary>
  /// <param name="session">Betroffene Session.</param>
  /// <returns>True, wenn das nächste Formular aktualisiert werden soll, sonst false.</returns>
  public static bool GetFormRefresh(this ISession session)
  {
    var key = "FormRefresh";
    return session.GetBoolean(key) ?? false;
  }
}
