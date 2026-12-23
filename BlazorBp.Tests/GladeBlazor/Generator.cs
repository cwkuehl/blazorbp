// <copyright file="Generator.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

using System.Diagnostics;
using System.Linq.Expressions;
using System.Text;
using System.Xml;
using BlazorSpa.Base;
using CSBP.Services.Base;

namespace GladeBlazor;

[DebuggerDisplay("Name = {Name}, Type = {Type}, Text = {Text}, Tooltip = {Tooltip}, Left = {Left}, Top = {Top}")]
class Control
{
  public string Name { get; set; }
  public string Type { get; set; }
  public string Text { get; set; }
  public string Tooltip { get; set; }
  public int Left { get; set; } = -1;
  public int Top { get; set; } = -1;
  public int Width { get; set; } = -1;
  public int Height { get; set; } = -1;
  public int Sort { get; set; } = -1;
  public List<Control> Children { get; set; } = new();
  public Control? Parent { get; set; }

  public Control(string name, string type, string text, string tooltip, Control? parent)
  {
    Name = name;
    Type = type;
    Text = text;
    Tooltip = tooltip;
    Parent = parent;
  }
}

public class Generator
{
  /// <summary>
  /// Formulare in einem Blazor-Projekt erzeugen aus Glade-Dateien.
  /// </summary>
  /// <param name="file">Betroffene Glade-Datei.</param>
  /// <param name="modalfile">Betroffene Glade-Datei als modaler Dialog.</param>
  /// <param name="nomodalfile">Betroffene Glade-Datei als nicht modaler Dialog.</param>
  /// <param name="resfile">Betroffene Resource-Datei.</param>
  /// <param name="genpath">Betroffener Basis-Pfad zum Generieren.</param>
  public static void Generate(string file, string? modalfile, string? nomodalfile, string resfile, string genpath)
  {
    var resxml = new XmlDocument();
    resxml.Load(resfile);
    var root = new Control("Root", "Form", "", "", null);
    Control? modalroot = null;
    Control? nomodalroot = null;
    ParseGlade(root, file, resxml);
    if (!string.IsNullOrEmpty(modalfile))
    {
      modalroot = new Control("ModalRoot", "Form", "", "", null);
      ParseGlade(modalroot, modalfile, resxml);
      nomodalfile = null;
    }
    if (!string.IsNullOrEmpty(nomodalfile))
    {
      nomodalroot = new Control("NoModalRoot", "Form", "", "", null);
      ParseGlade(nomodalroot, nomodalfile, resxml);
    }
    var area = Functions.ToFirstUpper(Directory.GetParent(file)?.Name, true);
    var form = Path.GetFileName(file).Left(5).ToUpper();
    var form2 = modalfile != null ? Path.GetFileName(modalfile).Left(5).ToUpper() : nomodalfile != null ? Path.GetFileName(nomodalfile).Left(5).ToUpper() : null;
    var title = ReadResource(resxml, $"{form}.title") ?? form;
    var table = GetControls(root.Children, a => a.Type == "GtkTreeView").FirstOrDefault();
    var sorttable = "";
    List<Control>? rowcontrols = null;
    GenerateModel(genpath, root, area, form, null, title, "");
    if (!string.IsNullOrEmpty(modalfile))
      GenerateModel(genpath, modalroot, area, form2, form, title, "Modal");
    else if (!string.IsNullOrEmpty(nomodalfile))
      GenerateModel(genpath, nomodalroot, area, form2, form, title, "NoModal");
    if (modalroot != null || nomodalroot != null)
    {
      if (table == null)
        throw new Exception("Table fehlt.");
      rowcontrols = GenerateModel(genpath, modalroot ?? nomodalroot, area, form, null, title, "TableRow");
      sorttable = GenerateTableModels(genpath, rowcontrols, area, form, title, table.Text, nomodalfile != null);
    }
    GenerateRazor(genpath, root, modalroot, nomodalroot, rowcontrols, area, form, form2, title, sorttable);
  }

  /// <summary>
  /// Model erzeugen.
  /// </summary>
  /// <param name="genpath">Betroffener Basis-Pfad zum Generieren.</param>
  /// <param name="root">Root-Control für das Formular.</param>
  /// <param name="area">Betroffene Area.</param>
  /// <param name="form">Betroffenes Formular.</param>
  /// <param name="form0">Betroffenes Formular 0.</param>
  /// <param name="title">Betroffener Titel.</param>
  /// <param name="prefix">Betroffener Prefix.</param>
  private static List<Control> GenerateModel(string genpath, Control? root, string area, string? form, string? form0, string title, string prefix)
  {
    if (root == null)
      return new();
    var table = false;
    var modal = false;
    var nomodal = false;
    var baseclass = "PageModelBase";
    var besch = "das ";
    if (prefix == "Modal")
    {
      prefix = "";
      modal = true;
      besch = "das modale ";
    }
    if (prefix == "NoModal")
    {
      prefix = "";
      nomodal = true;
      besch = "das nicht modale ";
    }
    if (prefix == "TableRow")
    {
      table = true;
      baseclass = "TableRowModelBase";
      besch = "eine Zeile in der Tabelle von ";
    }
    Funktionen.MachNichts(nomodal);
    var sb = new StringBuilder();
    var sbt = new StringBuilder();
    var sbt2 = new StringBuilder();
    var sbt3 = new StringBuilder();
    var sbt4 = new StringBuilder();
    var sbt5 = new StringBuilder();
    var sbt6 = new StringBuilder();
    var sbt7 = new StringBuilder(); // für SetMandatoryHiddenReadonly
    var controls = GetControls(root.Children, a => (a.Name == "refresh" || !string.IsNullOrEmpty(a.Text)) && a.Children.Count <= 0, true); // mit Labels und End-Steuerelemente
    System.Diagnostics.Debug.Print($"{DateTime.Now.ToString("HH:mm:ss.fff")} GenerateModel: {controls.Count} controls: {string.Join(", ", controls.Select(a => a.Name))}");
    if (table) // || modal)
    {
      controls = GetControls(controls, a => a.Name != "ok" && a.Name != "abbrechen" && a.Name != "angelegt" && a.Name != "geaendert");
      controls.Add(new Control("AngelegtAm", "GtkEntry", "Angelegt am", "Der Zeitpunkt der Anlage", root) { Sort = 1000 });
      controls.Add(new Control("AngelegtVon", "GtkEntry", "Angelegt von", "Die Benutzer-ID der Anlage", root) { Sort = 1001 });
      controls.Add(new Control("GeaendertAm", "GtkEntry", "Geändert am", "Der Zeitpunkt der letzten Änderung", root) { Sort = 1002 });
      controls.Add(new Control("GeaendertVon", "GtkEntry", "Geändert von", "Die Benutzer-ID der letzten Änderung", root) { Sort = 1003 });
    }
    controls = controls.OrderBy(a => a.Sort).ToList();
    var lastc = controls.Last();
    foreach (var c in controls)
    {
      if (IgnoreControl(c))
        continue;
      var n = c.Text.Replace("_", "");
      var typ = "string";
      if (c.Name == "AngelegtAm" || c.Name == "GeaendertAm")
        typ = "DateTime";
      sb.AppendLine($$"""
  /// <summary>Holt oder setzt {{n}}.</summary>
  [Display(Name = "{{c.Text}}", Description = "{{c.Tooltip}}")]
  //// [Required(ErrorMessage = "{{n}} muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "{{n}} darf maximal {1} Zeichen lang sein.")]
  public {{typ}}? {{Functions.ToFirstUpper(c.Name)}} { get; set; }
""");
      if (c != lastc)
        sb.AppendLine();
      var na = c.Name.ToFirstUpper();
      if ((table || modal) && !IgnoreControl(c) && na != "Ok" && na != "Abbrechen" && !na.StartsWith("Angelegt") && !na.StartsWith("Geaendert"))
      {
        sbt.AppendLine($$"""
  /// <summary>Holt oder setzt die Spalte {{n}}.</summary>
  public string? {{Functions.ToFirstUpper(c.Name)}} { get; set; }

""");
        sbt2.AppendLine($$"""      {{Functions.ToFirstUpper(c.Name)}} = {{Functions.ToFirstUpper(c.Name)}},""");
        sbt3.AppendLine($$"""      {{Functions.ToFirstUpper(c.Name)}} = m.{{Functions.ToFirstUpper(c.Name)}},""");
        sbt4.AppendLine($$"""    {{Functions.ToFirstUpper(c.Name)}} = {{Functions.ToFirstUpper(c.Name)}},""");
        sbt5.AppendLine($$"""    {{Functions.ToFirstUpper(c.Name)}},""");
        sbt6.AppendLine($$"""    m.{{Functions.ToFirstUpper(c.Name)}},""");
      }
      sbt7.AppendLine($$"""    // SetMandatoryHiddenReadonly(nameof({{Functions.ToFirstUpper(c.Name)}}), false, false, mode == Delete, false);""");
    }
    var model = $$"""
// <copyright file="{{form}}{{prefix}}Model.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Models.{{area}};

using System.ComponentModel.DataAnnotations;
using BlazorSpa.Core.Base;
using CSBP.Services.Apis.Models;
using CSBP.Services.Base;
using static BlazorSpa.Core.Base.DialogTypeEnum;

""";
    if (table)
    {
      model += $$"""

/// <summary>
/// TodoModel-Klasse für Formular {{form}} {{title}}.
/// TODO Durch passendes Model ersetzen und löschen.
/// </summary>
[Serializable]
public class {{form}}TodoModel
{
""";
    if (table)
    {
      model += $$"""

  /// <summary>Holt oder setzt Nr.</summary>
  [Display(Name = "Nr.", Description = "Nummer")]
  public string? Nummer { get; set; }


""";
    }
      model += $$"""
{{sbt}}  /// <summary>Holt oder setzt die Spalte Angelegt_Am.</summary>
  public DateTime? Angelegt_Am { get; set; }

  /// <summary>Holt oder setzt die Spalte Angelegt_Von.</summary>
  public string? Angelegt_Von { get; set; }

  /// <summary>Holt oder setzt die Spalte Geaendert_Am.</summary>
  public DateTime? Geaendert_Am { get; set; }

  /// <summary>Holt oder setzt die Spalte Geaendert_Von.</summary>
  public string? Geaendert_Von { get; set; }
}

""";
    }
      model += $$"""

/// <summary>
/// Model-Klasse für {{besch}}Formular {{form}} {{title}}.
/// </summary>
[Serializable]
public class {{form}}{{prefix}}Model : {{baseclass}}
{

""";
    if (table)
    {
      model += $$"""

  /// <summary>Holt oder setzt Nr.</summary>
  [Display(Name = "Nr.", Description = "Nummer")]
  public string? Nummer { get { return Id; } set { Id = value; } }


""";
    }
      model += $$"""
{{sb}}
""";
    if (table)
    {
      model += $$"""

  /// <summary>Kopiert die Werte in ein Model.</summary>
  /// <param name="daten">Service-Daten für den Datenbankzugriff.</param>
  /// <returns>Das kopierte Model.</returns>
  public {{form}}TodoModel To(ServiceDaten daten)
  {
    return new {{form}}TodoModel
    {
      // TODO Mandant_Nr = daten.MandantNr,
{{sbt2}}      Angelegt_Am = AngelegtAm,
      Angelegt_Von = AngelegtVon,
      Geaendert_Am = GeaendertAm,
      Geaendert_Von = GeaendertVon,
    };
  }

  /// <summary>Kopiert die Werte aus einem Model.</summary>
  /// <param name="m">Zu kopierendes Model.</param>
  /// <returns>Das kopierte Model.</returns>
  public static {{form}}TableRowModel From({{form}}TodoModel m)
  {
    return new {{form}}TableRowModel
    {
      Nummer = m.Nummer,
{{sbt3}}      AngelegtAm = m.Angelegt_Am,
      AngelegtVon = m.Angelegt_Von,
      GeaendertAm = m.Geaendert_Am,
      GeaendertVon = m.Geaendert_Von,
    };
  }
""";
    }
    else if (modal)
    {
      model += $$"""

  /// <summary>Kopiert die Werte in ein Model.</summary>
  /// <param name="daten">Service-Daten für den Datenbankzugriff.</param>
  /// <returns>Das kopierte Model.</returns>
  public {{form0}}TodoModel To(ServiceDaten daten) => new()
  {
    // TODO Mandant_Nr = daten.MandantNr,
{{sbt4}}  };

  /// <summary>Kopiert die Werte aus einem Model.</summary>
  /// <param name="m">Zu kopierendes Model.</param>
  public void From({{form0}}TableRowModel m) =>
  (
{{sbt5.ToString()[..^2]}}
    // TODO , Angelegt, Geaendert
  ) = (
{{sbt6.ToString()[..^2]}}
    // TODO , ModelBase.FormatDateOf(m.AngelegtAm, m.AngelegtVon), ModelBase.FormatDateOf(m.GeaendertAm, m.GeaendertVon)
  );

""";
    }
    if (!table)
    {
      model += $$"""

  /// <summary>Setzt die Werte und Modi für das Model.</summary>
  /// <param name="mode">Betroffener Modus.</param>
  public void SetMhrf(DialogTypeEnum mode)
  {
    if (mode == New || mode == Copy)
    {
      // TODO Nummer = "";
    }
    if (mode == New)
    {
      // TODO Thema = null;
    }
    // TODO SetMandatoryHiddenReadonly(nameof(Nummer), true, false, true, false);
    // SetMandatoryHiddenReadonly(nameof(Thema), true, false, mode == Delete, mode == New);
{{Functions.Iif(sbt7.Length <= 2, "", sbt7.ToString())}}
    // SetMandatoryHiddenReadonly(nameof(Angelegt), false, mode == New || mode == Copy, true);
    // SetMandatoryHiddenReadonly(nameof(Geaendert), false, mode == New || mode == Copy, true);
    // SetMandatoryHiddenReadonly(nameof(Ok), false, false, false, mode == Delete);
  }
""";
    }
    model += $$"""

}

""";
    var path = Path.Combine(genpath, "Models", area);
    Directory.CreateDirectory(path);
    File.WriteAllText(Path.Combine(path, $"{form}{prefix}Model.cs"), model);
    return controls;
  }

  /// <summary>
  /// TableModel erzeugen.
  /// </summary>
  /// <param name="genpath">Betroffener Basis-Pfad zum Generieren.</param>
  private static string GenerateTableModels(string genpath, List<Control> controls, string area, string form, string title, string table, bool nomodal = false)
  {
    if (controls == null)
      return "";
    var sb = new StringBuilder();
    foreach (var c in controls)
    {
      var n = c.Text.Replace("_", "");
      if (!c.Name.StartsWith("Angelegt") && !c.Name.StartsWith("Geaendert"))
      {
        sb.AppendLine($$"""
    <TableColumn Field="@nameof({{form}}TableRowModel.{{Functions.ToFirstUpper(c.Name)}})" SortField="@nameof({{form}}TodoModel.{{Functions.ToFirstUpper(c.Name)}})" TModel="{{form}}Model" TRTable="{{form}}TableRowModel"/>
""");
      }
    }
    var sorttable = $$"""
<CascadingValue Value="this">
<SortableTable Table="Table" NoData="" FormName="{{form.ToLower()}}" NoModal="{{Functions.Iif(nomodal, "true", "false")}}" EditAktion="true" DeleteAktion="true" CopyAktion="true" NewAktion="true" TModel="{{form}}Model" TRTable="{{form}}TableRowModel">
  <ChildContent>
{{sb}}    <TableColumn Field="@nameof({{form}}TableRowModel.AngelegtAm)" SortField="@nameof({{form}}TodoModel.Angelegt_Am)" TModel="{{form}}Model" TRTable="{{form}}TableRowModel"/>
    <TableColumn Field="@nameof({{form}}TableRowModel.AngelegtVon)" SortField="@nameof({{form}}TodoModel.Angelegt_Von)" TModel="{{form}}Model" TRTable="{{form}}TableRowModel"/>
    <TableColumn Field="@nameof({{form}}TableRowModel.GeaendertAm)" SortField="@nameof({{form}}TodoModel.Geaendert_Am)" TModel="{{form}}Model" TRTable="{{form}}TableRowModel"/>
    <TableColumn Field="@nameof({{form}}TableRowModel.GeaendertVon)" SortField="@nameof({{form}}TodoModel.Geaendert_Von)" TModel="{{form}}Model" TRTable="{{form}}TableRowModel"/>
  </ChildContent>
</SortableTable>
</CascadingValue>


""";
    return sorttable;
  }

  /// <summary>
  /// Soll Control bei Generierung ignoriert werden?
  /// </summary>
  /// <param name="c">Betroffenes Control.</param>
  /// <returns>True, wenn das Control nicht generiert werden soll.</returns>
  private static bool IgnoreControl(Control? c)
  {
    if (c == null || c.Type != "GtkButton")
      return false;
    var n = c.Name.ToLower();
    return n == "undo" || n == "redo" || n == "newaction" || n == "edit" || n == "delete" || n == "copy"; // || n == "refresh";
  }

  /// <summary>
  /// Razor-Datei erzeugen.
  /// </summary>
  /// <param name="genpath">Betroffener Basis-Pfad zum Generieren.</param>
  /// <param name="root">Root-Control für das Formular.</param>
  /// <param name="modalroot">Root-Control für das modale Formular.</param>
  /// <param name="nomodalroot">Root-Control für das nicht modale Formular.</param>
  /// <param name="rowcontrols">Controls für die Tabellenzeile.</param>
  /// <param name="area">Betroffene Area.</param>
  /// <param name="form">Betroffenes Formular.</param>
  /// <param name="form2">Betroffenes modales Formular.</param>
  /// <param name="title">Betroffener Titel.</param>
  /// <param name="sorttable">Sortierbare Tabelle.</param>
  private static void GenerateRazor(string genpath, Control root, Control? modalroot, Control? nomodalroot, List<Control>? rowcontrols, string area, string form, string? form2, string title, string sorttable)
  {
    var sbr = new StringBuilder(); // für Haupt-Formular razor
    var sb = new StringBuilder(); // temporärer StringBuilder für Controls
    var sbr2 = new StringBuilder(); // für Modal- oder NoModal-Formular
    var sbm = new StringBuilder(); // für TodoModel
    var rowmodel = modalroot == null && nomodalroot == null ? "TableRowModelBase" : $"{form}TableRowModel";
    var first = rowcontrols == null ? null : rowcontrols.First().Name.ToFirstUpper();

    sbr.Append($$"""
@page "/{{area.ToLower()}}/{{form.ToLower()}}/{id?}"
@using CSBP.Services.Apis.Models
@inherits BlazorComponent<{{form}}Model, {{rowmodel}}>
@attribute [Authorize(Roles = "User, Admin, Superadmin")]

<SectionContent SectionName="title">@Title</SectionContent>
<PageTitle>@Title</PageTitle>

{{sorttable}}<EditForm Enhance method="post" EditContext="EditContext" OnValidSubmit="Submit" FormName="{{form.ToLower()}}">
  <DataAnnotationsValidator/>
  <ValidationSummary class="text-danger"/>
  <InputText type="hidden" @bind-Value="Model!.Nr"/>
  <input type="hidden" name="SubmitControl"/>

""");
    var controls = GetControls(root.Children, a => a.Children.Count <= 0);
    Control? parent = null;
    sb.AppendLine($"""  <div class="row mt-1 g-0">""");
    foreach (var c in controls)
    {
      var n = c.Text.Replace("_", "");
      if (parent != c.Parent)
      {
        parent = c.Parent;
        sb.AppendLine($"  </div>");
        sb.AppendLine($"""  <div class="row mt-1 g-0">""");
      }
      if (c.Type == "GtkButton")
      {
        if (!IgnoreControl(c))
          sb.AppendLine($$"""    <SubmitButton class="btn btn-secondary col-md-2 ms-1" For="@(() => Model!.{{Functions.ToFirstUpper(c.Name)}})"/>""");
      }
      else
        sb.AppendLine($$"""    <LabelInputValid AutoPostback="" For="@(() => Model!.{{Functions.ToFirstUpper(c.Name)}})" maxlength="255" VerticalColClass="form-group col-md-2"/>""");
    }
    sb.AppendLine($"  </div>");
    sbr.Append(sb);
    sbr.Append($$"""
  <!-- TODO btn-primary festlegen -->
</EditForm>


""");
    if (modalroot != null)
    {
      sbr.Append($$"""
<{{form2}} {{form2}}Model="{{form2}}Model" ModalId="@Model.ModalId" ModalArt="@Model.ModalArt" ModalEditContext="@ModalEditContext" ModalMessages="@ModalMessages"/>


""");
      sbr2.Append($$"""
@code {
  /// <summary>Holt oder setzt das Model.</summary>
  [Parameter]
  public {{form2}}Model? {{form2}}Model { get; set; }

  /// <summary>Holt oder setzt die Id im modalen Dialogs.</summary>
  [Parameter]
  public string? ModalId { get; set; }

  /// <summary>Holt oder setzt die Art des modalen Dialogs (Neu, Bearbeiten, Löschen).</summary>
  [Parameter]
  public string? ModalArt { get; set; }

  /// <summary>Betroffener EditContext.</summary>
  [Parameter]
  public EditContext? ModalEditContext { get; set; }

  /// <summary>Betroffener ValidationMessageStore.</summary>
  [Parameter]
  public ValidationMessageStore? ModalMessages { get; set; }
}

@if (string.IsNullOrEmpty(ModalId))
{
  <EditForm Enhance method="post" EditContext="ModalEditContext" FormName="{{form2?.ToLower()}}modal"></EditForm>
}
else
{
<div class="modal xxxfade" id="idmodal" tabindex="-1" role="dialog" aria-labelledby="lbldetails" aria-hidden="true">
  <div class="modal-dialog modal-lg" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <h5 class="modal-title" id="lbldetails">TODO @Functions.Iif(ModalArt == "Table_Edit", "ändern", Functions.Iif(ModalArt == "Table_Delete", "löschen", Functions.Iif(ModalArt == "Table_Copy", "kopieren", "erfassen")))</h5>
        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Schließen"></button>
      </div>
      <div class="modal-body">
        <EditForm Enhance method="post" EditContext="ModalEditContext" OnValidSubmit="ModalSubmit" FormName="{{form2?.ToLower()}}modal">
          @* <DataAnnotationsValidator/> *@
          <ValidationSummary class="text-danger"/>
          <InputText type="hidden" @bind-Value="{{form2}}Model!.Nr"/>
          <InputText type="hidden" @bind-Value="{{form2}}Model!.ReadonlyHiddenError"/>
          <input type="hidden" name="SubmitControl"/>

""");
      controls = GetControls(modalroot.Children, a => a.Children.Count <= 0 && a.Type != "GtkTreeView");
      parent = null;
      sb.Length = 0;
      sb.AppendLine($"""
          <div class="row mt-1 g-0">
""");
      foreach (var c in controls)
      {
        var n = c.Text.Replace("_", "");
        if (parent != c.Parent)
        {
          parent = c.Parent;
          sb.AppendLine($"          </div>");
          sb.AppendLine($"""          <div class="row mt-1 g-0">""");
        }
        if (c.Type == "GtkButton")
        {
          if (c.Name == "abbrechen")
          {
            sb.AppendLine($$"""            <SubmitButton class="btn btn-secondary col-md-2 ms-1" For="@(() => {{form2}}Model!.Abbrechen)"/>""");
            sb.AppendLine($$"""            @* TODO <button type="button" class="btn btn-secondary col-md-2 ms-1" data-bs-dismiss="modal">Abbrechen</button> *@""");
          }
          else
            sb.AppendLine($$"""            <SubmitButton class="btn btn-{{Functions.Iif(c.Name == "ok", "primary", "secondary")}} col-md-2 ms-1" For="@(() => {{form2}}Model!.{{Functions.ToFirstUpper(c.Name)}})"/>""");
        }
        else
        {
          sb.AppendLine($$"""            <LabelInputValid AutoPostback="" For="@(() => {{form2}}Model!.{{Functions.ToFirstUpper(c.Name)}})" VerticalColClass="form-group col-md-2"/>""");
          if (c.Name != "angelegt" && c.Name != "geaendert")
            sbm.AppendLine($$"""      {{Functions.ToFirstUpper(c.Name)}} = "{{Functions.ToFirstUpper(c.Name)}}1",""");
        }
      }
      sb.AppendLine($"          </div>");
      sbr2.Append(sb);
      sbr2.Append($$"""
        </EditForm>
      </div>
    </div>
  </div>
</div>
}

@code {
  /// <summary>Initialisierung der Komponente.</summary>
  protected override void OnInitialized()
  {
  }
 
  /// <summary>Submit-Methode für das modale Formular wird fast nie aufgerufen.</summary>
 public void ModalSubmit()
  {
    if ({{form2}}Model != null)
    {
      Functions.MachNichts();
    }
  }
}

""");
    }
    if (nomodalroot != null)
    {
      sbr2.Append($$"""
@page "/{{area.ToLower()}}/{{form2?.ToLower()}}/{id?}"
@using CSBP.Services.Apis.Models
@inherits BlazorComponent<{{form2}}Model, TableRowModelBase>
@attribute [Authorize(Roles = "User, Admin, Superadmin")]

<SectionContent SectionName="title">@Title</SectionContent>
<PageTitle>@Title</PageTitle>

<CascadingValue Value="this">
</CascadingValue>

<EditForm Enhance method="post" EditContext="EditContext" OnSubmit="Submit" FormName="{{form2?.ToLower()}}">
  <DataAnnotationsValidator/>
  <ValidationSummary class="text-danger"/>
  <InputText type="hidden" @bind-Value="Model!.Nr"/>
  @* <InputText type="hidden" @bind-Value="Model!.ReadonlyHiddenError"/> *@
  <input type="hidden" name="SubmitControl"/>

""");
      controls = GetControls(nomodalroot.Children, a => a.Children.Count <= 0 && a.Type != "GtkTreeView");
      parent = null;
      sb.Length = 0;
      sb.AppendLine($"""
  <div class="row mt-1 g-0">
""");
      foreach (var c in controls)
      {
        var n = c.Text.Replace("_", "");
        if (parent != c.Parent)
        {
          parent = c.Parent;
          sb.AppendLine($"  </div>");
          sb.AppendLine($"""  <div class="row mt-1 g-0">""");
        }
        if (c.Type == "GtkButton")
        {
          if (c.Name == "abbrechen")
          {
            sb.AppendLine($$"""    <SubmitButton class="btn btn-secondary col-md-2 ms-1" For="@(() => Model!.Abbrechen)"/>""");
            sb.AppendLine($$"""    @* TODO <button type="button" class="btn btn-secondary col-md-2 ms-1" data-bs-dismiss="modal">Abbrechen</button> *@""");
          }
          else
            sb.AppendLine($$"""    <SubmitButton class="btn btn-{{Functions.Iif(c.Name == "ok", "primary", "secondary")}} col-md-2 ms-1" For="@(() => Model!.{{Functions.ToFirstUpper(c.Name)}})"/>""");
        }
        else
        {
          sb.AppendLine($$"""    <LabelInputValid AutoPostback="" For="@(() => Model!.{{Functions.ToFirstUpper(c.Name)}})" VerticalColClass="form-group col-md-2"/>""");
          if (c.Name != "angelegt" && c.Name != "geaendert")
            sbm.AppendLine($$"""      {{Functions.ToFirstUpper(c.Name)}} = "{{Functions.ToFirstUpper(c.Name)}}1",""");
        }
      }
      sb.AppendLine($"  </div>");
      sbr2.Append(sb);
      sbr2.Append($$"""
</EditForm>

@code {
  /// <summary>
  /// Initialisierung des Models.
  /// </summary>
  /// <param name="id0">Betroffene Id mit vorangestelltem Dialogtyp.</param>
  /// <param name="model">Evtl. gelesenes Model.</param>
  /// <param name="table">Evtl. gelesenes Table-Model.</param>
  protected override void Init(string? id0, {{form2}}Model? model = null, TableModelBase<TableRowModelBase>? table = null)
  {
    var daten = ServiceDaten;
    var (dt, id) = Formular.GetDtId(id0);
    if (model != null)
      Model = model;
    if (Model == null)
    {
      Model = new {{form2}}Model
      {
        DialogType = dt,
        Nr = id,
      };
      if (dt == DialogTypeEnum.Edit || dt == DialogTypeEnum.Delete || dt == DialogTypeEnum.Copy)
      {
        // TODO Lesen des Models aus der Datenbank, z.B.:
        // var r = StockService.GetStock(daten, id ?? "");
        // if (r.Ok && r.Ergebnis != null)
        //   Model.From(r.Ergebnis);
      }
      Model.SetMhrf(dt);
    }
    Model.Nr = id;
    InitEditContext(Model);
    // TODO Lesen der Listen für Auswahlfelder, z.B.:
    // var l0 = Get(StockService.GetStateList(daten));
    // Model.AuswahlStatus = InsertEmpty(l0?.Select(a => new ListItem(a.Schluessel, a.Wert)).ToList());
  }

  /// <summary>Initialisierung der Komponente.</summary>
  protected override void OnInitialized()
  {
    if (OnInitializedFormular("{{form2}}", "TODO Titel - {{form2}}", Id, false))
      return;
  }
 
  /// <summary>
  /// Verarbeitung des Postbacks.
  /// </summary>
  /// <param name="submit">Betroffener Submit-Parameter.</param>
  /// <returns>True, wenn das Formular geschlossen werden soll, sonst false.</returns>
  protected override bool Submit(string? submit)
  {
    var daten = ServiceDaten;
    if (Valid && submit == nameof(Model.Ok))
    {
      // var o = Model.To(daten);
      // var r = Model.DialogType == DialogTypeEnum.Delete
      //   ? StockService.DeleteStock(daten, o)
      //   : StockService.SaveStock(daten, o.Uid, o.Bezeichnung, o.Kuerzel, o.SignalPrice1, o.Sorting, o.Datenquelle, o.Status, o.Relation_Uid, o.Notiz, o.Type, o.Currency, Model.Anlage);
      // if (r.Ok)
      // {
      //   SetFormRefresh();
      //   return true;
      // }
      // else
      //   Get(r, ModalMessages);
    }
    if (submit == nameof(Model.Abbrechen))
      return true;
    return false;
  }

  /// <summary>
  /// Kopieren von Daten im Model, die nicht über Postback gesendet werden.
  /// </summary>
  /// <param name="model">Betroffenes Model, das geändert werden soll.</param>
  /// <param name="model0">Model, aus dem kopiert werden soll.</param>
  protected override void CopyNotPostbackData({{form2}}Model model, {{form2}}Model model0)
  {
    model.DialogType = model0.DialogType;
    model.ReadonlyHiddenError = model0.ReadonlyHiddenError;
  }
}

""");

    }
    sbr.Append($$"""
@code {

""");
    if (modalroot != null)
    {
      sbr.Append($$"""
  /// <summary>Holt oder setzt das 1. Modal-Model.</summary>
  [SupplyParameterFromForm]
  protected {{form2}}Model {{form2}}Model { get; set; } = default!;

""");
    }
    sbr.Append($$"""

  /// <summary>Holt oder setzt den betroffenen Service.</summary>
  [Inject]
  private CSBP.Services.Apis.Services.IStockService StockService { get; set; } = default!;

  /// <summary>
  /// Initialisierung des Models.
  /// </summary>
  /// <param name="id">Betroffene Id.</param>
  /// <param name="model">Evtl. gelesenes Model.</param>
  /// <param name="table">Evtl. gelesenes Table-Model.</param>
  protected override void Init(string? id, {{form}}Model? model = null, TableModelBase<{{rowmodel}}>? table = null)
  {
    var daten = ServiceDaten;
    if (model != null)
      Model = model;
    if (Model == null)
    {
      Model = new {{form}}Model
      {
        Nr = id,
        // TODO Mandant = daten.MandantNr,
      };
      Model.SetMhrf(DialogTypeEnum.New);
    }
    Model.Nr = id;

""");
    if (modalroot == null && nomodalroot == null)
      sbr.Append($$"""
    InitEditContext(Model);

""");
    else if (modalroot != null)
    {
      sbr.Append($$"""
    if (table != null)
      Table = table;
    if (Table == null)
      Table = new TableModelBase<{{rowmodel}}>
      {
        SelectedPage = 1,
        RowsPerPage = GetRowsPerPage(),
        SelectedRow = 1,
        SortColumn = $"{nameof({{form}}TodoModel.{{first}})}#+",
      };
    Table.Nr = id;
    if ({{form2}}Model == null)
      {{form2}}Model = new {{form2}}Model
      {
        // TODO Nummer = "1",
        // Beschreibung = null,
      };
    {{form2}}Model.Nr = id;
    InitEditContext(Model, {{form2}}Model);

""");
    }
    else
    {
      sbr.Append($$"""
    if (table != null)
      Table = table;
    if (Table == null)
      Table = new TableModelBase<{{rowmodel}}>
      {
        SelectedPage = 1,
        RowsPerPage = GetRowsPerPage(),
        SelectedRow = 1,
        SortColumn = $"{nameof({{form}}TodoModel.{{first}})}#+",
      };
    Table.Nr = id;
    InitEditContext(Model);
    // TODO Lesen der Listen für Auswahlfelder, z.B.:
    // var lk = Get(StockService.GetConfigurationList(daten, null, "1"));
    // Model.AuswahlKonfiguration = InsertEmpty(lk?.Select(a => new ListItem(a.Uid, a.Bezeichnung)).ToList());

""");
    }
    sbr.Append($$"""
  }

  /// <summary>
  /// Aktualisierung nach Undo/Redo.
  /// </summary>
  protected override void Refresh()
  {
    // TODO TableData(Table, Messages);
  }

  /// <summary>
  /// Initialisierung des Formulars kann wegen EditContext nicht asynchron sein:
  /// -Formular-Manager braucht eine Id, ansonsten Redirect mit neuer Guid.
  /// -Lesen des Models aus der Session, ansonsten Initialisierung des Models.
  /// </summary>
  protected override void OnInitialized()
  {
    if (OnInitializedFormular("{{form}}", "{{title}} - {{form}}", Id, true))
      return;

    // TODO Alle Submit-Aktionen, die vor dem Rendern der Komponenten ausgeführt werden müssen.
    // var handler = HttpContext.Request.Query["handler"];
    // if (handler == "Table_All")
    // {
    //   Model.SetMhrf(DialogTypeEnum.Copy, ServiceDaten);
    //   WriteFormularModel(Model.Nr ?? "0", Model);
    // }
    // var submit = Model.Submit ?? "";
    // if (submit == nameof(Model.Import))
    // {
    //   var l = SaveUploadFiles("{{form}}", "filehochladen");
    // }
  }

""");
    if (modalroot != null)
    {
      sbr.Append($$"""

  /// <summary>
  /// Dialog wird über Tabellen-Aktion informiert und kann für den Aufruf eines modalen Dialogs benutzt werden.
  /// </summary>
  /// <param name="form">Betroffenes Postback-Formular.</param>
  /// <param name="handler">Handler aus Tabellen-Aktion.</param>
  /// <param name="id">Id aus Tabellen-Aktion.</param>
  /// <param name="id2">Id aus 2. modalen Dialog.</param>
  public override void HandleModal(string? form, string? handler, string? id, string? id2)
  {
    var (dt, msubmit, mvalid) = HandleModal1(form, "{{form.ToLower()}}t", "{{form2?.ToLower()}}modal", {{form2}}Model.GetSubmit(HttpContext.Request), nameof({{form2}}Model.Abbrechen), handler, id);
    if (dt == DialogTypeEnum.New)
    {
      {{form2}}Model.SetMhrf(dt);
      Model.ModalArt = handler;
      Model.ModalId = id;
    }
    else if (dt == DialogTypeEnum.Edit || dt == DialogTypeEnum.Delete || dt == DialogTypeEnum.Copy)
    {
      var i = Functions.ToInt32(id);
      var l = Table?.Liste ?? TableData(Table, ModalMessages);
      if (l != null && i >= 1 && l.Count() >= i)
      {
        var ds = l.Skip(i - 1).FirstOrDefault();
        if (ds != null)
        {
          {{form2}}Model.From(ds);
          {{form2}}Model.SetMhrf(dt);
          Model.ModalArt = handler;
          Model.ModalId = id;
        }
      }
    }
    else if (dt == DialogTypeEnum.Postback)
    {
      if (mvalid && msubmit == nameof({{form2}}Model.Ok))
      {
        var dt1 = Formular.GetTableDialogType(Model.ModalArt);
        var daten = ServiceDaten;
        var o = {{form2}}Model.To(daten);
        var r = new ServiceErgebnis();
        // TODO var r = dt1 == DialogTypeEnum.Delete
        //   ? PrivateService.DeleteMemo(daten, o)
        //   : PrivateService.SaveMemo(daten, o.Uid, o.Thema, xml);
        if (r.Ok)
        {
          Model.ModalArt = null;
          Model.ModalId = null;
          Refresh();
        }
        else
          ModalMessages?.Add(() => {{form2}}Model, r.GetErrors());
      }
    }
    WriteFormularModel(Model.Nr ?? "0", Model);
  }

""");
    }
    if (nomodalroot != null)
    {
      sbr.Append($$"""

  /// <summary>
  /// Dialog wird über Tabellen-Aktion informiert und kann für den Aufruf eines nicht modalen Dialogs benutzt werden.
  /// </summary>
  /// <param name="form">Betroffenes Postback-Formular.</param>
  /// <param name="handler">Handler aus Tabellen-Aktion.</param>
  /// <param name="id">Id aus Tabellen-Aktion.</param>
  public override void HandleNoModal(string? form, string? handler, string? id)
  {
    HandleNoModal1(form, handler, id, "{{form2}}");
  }

""");
    }
    sbr.Append($$"""

  /// <summary>
  /// Verarbeitung des Postbacks.
  /// </summary>
  /// <param name="submit">Betroffener Submit-Parameter.</param>
  /// <returns>True, wenn das Formular geschlossen werden soll, sonst false.</returns>
  protected override bool Submit(string? submit)
  {
    if (Valid && submit == "OK")
    {
      var daten = ServiceDaten;
      var r = new ServiceErgebnis(); // TODO xxxService.yyy(daten, Model.abc);
      if (r != null)
      {
        Get(r);
        if (r.Ok)
          return true;
      }
    }
    // TODO if (submit == nameof(Model.Refresh))
    //   Refresh();
    // TODO if (submit == nameof(Model.Abbrechen))
    // if (submit == nameof(Model.Schliessen))
    //   return true;
    return false;
  }

""");
    if (modalroot != null || nomodalroot != null)
    {
      sbr.Append($$"""

  /// <summary>
  /// Bereitstellen der Tabellen-Daten mit Berücksichtigung der Filterung, Sortierung und Paginierung.
  /// </summary>
  /// <param name="m">Betroffenes TableRowModel.</param>
  /// <param name="messages">Betroffene Fehlermeldungen.</param>
  /// <returns>Tabellen-Daten als Liste.</returns>
  protected override List<{{form}}TableRowModel> TableData(TableModelBase<{{form}}TableRowModel>? m, ValidationMessageStore? messages)
  {
    var rm = m?.ReadModel;
    var daten = ServiceDaten;
    var r = new ServiceErgebnis<List<{{form}}TodoModel>>(new List<{{form}}TodoModel>());
    r.Ergebnis.Add(new {{form}}TodoModel()
    {
      Nummer = "1",
{{sbm}}    });
    if (rm != null)
      rm.PageCount = 0;
    // TODO var l0 = Get(PrivateService.GetClientList(daten, rm), messages);
    var l = r.Ergebnis?.Select(a => {{form}}TableRowModel.From(a)).ToList() ?? new List<{{form}}TableRowModel>();
    return UpdateTable(m, rm, l);
  }

""");
    }
    sbr.Append($$"""

  /// <summary>
  /// Kopieren von Daten im Model, die nicht über Postback gesendet werden.
  /// </summary>
  /// <param name="model">Betroffenes Model, das geändert werden soll.</param>
  /// <param name="model0">Model, aus dem kopiert werden soll.</param>
  protected override void CopyNotPostbackData({{form}}Model model, {{form}}Model model0)
  {
    model.ReadonlyHiddenError = model0.ReadonlyHiddenError;
  }
}

""");
    var path = Path.Combine(genpath, "Components", "Pages", area);
    Directory.CreateDirectory(path);
    File.WriteAllText(Path.Combine(path, $"{form}.razor"), sbr.ToString());
    if (modalroot != null || nomodalroot != null)
      File.WriteAllText(Path.Combine(path, $"{form2}.razor"), sbr2.ToString());
  }

  private static void ParseGlade(Control root, string file, XmlDocument resxml)
  {
    var settings = new XmlReaderSettings { ConformanceLevel = ConformanceLevel.Fragment, IgnoreWhitespace = false, IgnoreComments = true };
    using (var reader = XmlReader.Create(file, settings))
    {
      var cstack = new Stack<Control>();
      var ignore = false;
      cstack.Push(root);
      while (reader.Read())
      {
        if (reader.IsStartElement())
        {
          var n = reader.Name;
          if (ignore || n == "interface" || n == "requires" || n == "packing" || n == "placeholder" || n == "signal")
          {
            Funktionen.MachNichts();
          }
          else if (n == "GtkTreeSelection")
          {
            Funktionen.MachNichts();
          }
          else if (n == "child")
          {
            var c = cstack.Peek()?.Children.LastOrDefault();
            if (c != null)
              cstack.Push(c);
          }
          else if (n == "object")
          {
            var parent = cstack.Peek();
            var name = reader.GetAttribute("id") ?? "";
            var type = reader.GetAttribute("class") ?? "";
            if (type == "GtkTreeSelection" || type == "GtkImage")
              ignore = true;
            else if (type == "GtkEntry" && parent.Type == "GtkComboBoxText")
              ignore = true;
            else
            {
              if (type == "GtkButton" && name.EndsWith("Action"))
              {
                if (name == "newAction")
                  Funktionen.MachNichts();
                else
                  name = name.Substring(0, name.Length - 6);
              }
              var c = new Control(name, type, "", "", parent);
              // if (type == "GtkImage")
              // {
              //   var text = name.Replace("Image", "");
              //   //// c.Text = Functions.ToFirstUpper(text);
              //   c.Tooltip = ReadResource(resxml, $"Action.{text}") ?? Functions.ToFirstUpper(text);
              //   c.Text = c.Tooltip;
              // }
              parent.Children.Add(c);
            }
          }
          else if (n == "property")
          {
            var name = reader.GetAttribute("name");
            var value = reader.ReadElementContentAsString();
            var c = cstack.Peek().Children.Last();
            if (name == "left_attach" || name == "position")
              c.Left = int.Parse(value);
            else if (name == "top_attach")
              c.Top = int.Parse(value);
            else if (name == "width")
              c.Width = int.Parse(value);
            else if (name == "height")
              c.Height = int.Parse(value);
            else if (name == "label")
              c.Text = ReadResource(resxml, value) ?? value;
            else if (name == "tooltip_text")
            {
              c.Tooltip = ReadResource(resxml, value) ?? value;
              if (c.Type == "GtkButton" && string.IsNullOrEmpty(c.Text))
                c.Text = c.Tooltip;
            }
          }
          else
          {
            throw new Exception("Unbekanntes Element: " + reader.Name);
          }
        }
        else if (reader.NodeType == XmlNodeType.EndElement)
        {
          if (reader.Name == "object")
          {
            ignore = false;
          }
          if (reader.Name == "child")
          {
            cstack.Pop();
          }
        }
      }
    }
    // Schließen-Schaltfläche hinzufügen.
    var cs = GetControls(root.Children, a => a.Name == "abbrechen" || a.Name == "schliessen").FirstOrDefault();
    if (cs == null)
    {
      var c = new Control("schliessen", "GtkButton", "Schließen", "Schließen", root);
      root.Children.Add(c);
    }
    // Nr-Felder in Nummer umbenennen.
    cs = GetControls(root.Children, a => a.Name == "nr0").FirstOrDefault();
    if (cs != null)
      cs.Name = "nummer0";
    cs = GetControls(root.Children, a => a.Name == "nr").FirstOrDefault();
    if (cs != null)
      cs.Name = "nummer";
    // Sortieren nach Position sowie Label und Control zusammenführen.
    SortControls(root);
    SetControlSort(root.Children, 1);
  }

  private static List<Control> GetControls(List<Control> controls, Expression<Func<Control, bool>> where, bool debug = false)
  {
    if (debug)
      System.Diagnostics.Debug.Print($"{DateTime.Now.ToString("HH:mm:ss.fff")} GetControls 1: {controls.FirstOrDefault()?.Name ?? "leer"} von {controls.Count} , where: {where}");
    // var list = controls.Where(where.Compile()).ToList();
    // list.AddRange(controls.SelectMany(a => GetControls(a.Children, where)));
    var list = controls.SelectMany(a => GetControls(a.Children, where, debug)).ToList();
    if (debug)
      System.Diagnostics.Debug.Print($"{DateTime.Now.ToString("HH:mm:ss.fff")} GetControls 2: {controls.FirstOrDefault()?.Name ?? "leer"} von {controls.Count},  list: {string.Join(", ", list.Select(a => a.Name))} ({list.Count})");
    list.AddRange(controls.Where(where.Compile()).ToList());
    if (debug)
      System.Diagnostics.Debug.Print($"{DateTime.Now.ToString("HH:mm:ss.fff")} GetControls 3: {controls.FirstOrDefault()?.Name ?? "leer"} von {controls.Count}, list: {string.Join(", ", list.Select(a => a.Name))} ({list.Count})");
    return list;
  }

  private static int SetControlSort(List<Control> controls, int sort)
  {
    foreach (var c in controls)
    {
      sort = SetControlSort(c.Children, sort);
      c.Sort = sort++;
    }
    return sort;
  }

  private static string? ReadResource(XmlDocument resxml, string key)
  {
    var node = resxml.SelectSingleNode($"/root/data[@name='{key}']/value");
    return node?.InnerText;
  }

  private static void SortControls(Control root)
  {
    // Sortiere die Kinder des aktuellen Controls nach ihrer Position (Top, dann Left)
    root.Children = root.Children.OrderBy(c => c.Top).ThenBy(c => c.Left).ToList();

    // Führe Labels mit den entsprechenden Steuerelementen zusammen
    for (int i = 0; i < root.Children.Count; i++)
    {
      var control = root.Children[i];
      if (control.Type == "GtkLabel")
      {
        var name = control.Name.Substring(0, control.Name.Length - 1); // ohne '0' am Ende.
        var nextControl = GetControls(root.Children, a => a.Name == name).FirstOrDefault();
        if (nextControl != null)
        {
          // Füge das Label-Text zum nächsten Control hinzu.
          if (!string.IsNullOrEmpty(control.Text))
            nextControl.Text = control.Text;
          // Entferne das Label aus der Liste
          root.Children.RemoveAt(i);
          i--; // Korrigiere den Index nach dem Entfernen.
        }
      }
    }

    // Rekursive Sortierung für alle Kinder
    foreach (var child in root.Children)
    {
      SortControls(child);
    }
  }
}
