using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using MediaPortal.GUI.Library;

namespace HNBTecaj
{
  public class Plugin : GUIWindow, ISetupForm
  {
    private const string ApiUrl = "https://api.hnb.hr/tecajn-eur/v3";
    private static readonly string[] Currencies = { "AUD", "CAD", "CZK", "DKK", "HUF", "JPY", "NOK", "SEK", "CHF", "GBP", "USD", "PLN" };

    public override int GetID { get { return 16580; } set { } }
    public string PluginName() { return "HNBTecaj"; }
    public string Description() { return "Croatian National Bank (HNB) exchange rates"; }
    public string Author() { return "cane; clean-room MediaPortal 1.39 rebuild by gheitmann"; }
    public void ShowPlugin() { }
    public bool CanEnable() { return true; }
    public bool DefaultEnabled() { return true; }
    public bool HasSetup() { return false; }
    public int GetWindowId() { return GetID; }
    public bool GetHome(out string strButtonText, out string strButtonImage, out string strButtonImageFocus, out string strPictureImage)
    {
      strButtonText = "HNB Exchange Rates";
      strButtonImage = strButtonImageFocus = strPictureImage = string.Empty;
      return true;
    }

    public override bool Init()
    {
      return Load(GUIGraphicsContext.Skin + "\\HNBTecaj.xml");
    }

    protected override void OnPageLoad()
    {
      base.OnPageLoad();
      SetProperty("Date", "Loading HNB rates...");
      ThreadPool.QueueUserWorkItem(delegate { RefreshRates(); });
    }

    public override void OnAction(MediaPortal.GUI.Library.Action action)
    {
      if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PREVIOUS_MENU ||
          action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_CLOSE_DIALOG)
      {
        GUIWindowManager.ShowPreviousWindow();
        return;
      }
      base.OnAction(action);
    }

    private void RefreshRates()
    {
      try
      {
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        string json;
        using (var client = new WebClient())
        {
          client.Encoding = Encoding.UTF8;
          client.Headers.Add("User-Agent", "MediaPortal-HNBTecaj/1.1.1.999");
          json = client.DownloadString(ApiUrl);
        }
        var rows = Parse(json);
        if (rows.Count == 0)
        {
          SetProperty("Date", "No HNB rates returned");
          return;
        }
        SetProperty("Date", "HNB rate list " + rows[0].Number + " - " + rows[0].Date);
        foreach (var c in Currencies)
        {
          var r = rows.Find(x => x.Code == c);
          if (r == null)
          {
            SetProperty(c + ".Buy", "-");
            SetProperty(c + ".Mid", "-");
            SetProperty(c + ".Sell", "-");
            continue;
          }
          SetProperty(c + ".Buy", r.Buy);
          SetProperty(c + ".Mid", r.Mid);
          SetProperty(c + ".Sell", r.Sell);
        }
        SetProperty("Status", "Updated " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
      }
      catch (Exception ex)
      {
        Log.Error("HNBTecaj: refresh failed: {0}", ex.Message);
        SetProperty("Date", "HNB service unavailable");
        SetProperty("Status", ex.Message);
      }
    }

    private static List<Rate> Parse(string json)
    {
      var list = new List<Rate>();
      int i = 0;
      while (i < json.Length)
      {
        int start = json.IndexOf('{', i);
        if (start < 0) break;
        int end = json.IndexOf('}', start);
        if (end < 0) break;
        string obj = json.Substring(start, end - start + 1);
        string code = Field(obj, "valuta");
        if (!string.IsNullOrEmpty(code))
        {
          list.Add(new Rate
          {
            Number = Field(obj, "broj_tecajnice"),
            Date = Field(obj, "datum_primjene"),
            Code = code,
            Buy = Field(obj, "kupovni_tecaj"),
            Mid = Field(obj, "srednji_tecaj"),
            Sell = Field(obj, "prodajni_tecaj")
          });
        }
        i = end + 1;
      }
      return list;
    }

    private static string Field(string obj, string name)
    {
      string key = "\"" + name + "\"";
      int p = obj.IndexOf(key, StringComparison.Ordinal);
      if (p < 0) return "";
      p = obj.IndexOf(':', p + key.Length);
      if (p < 0) return "";
      p++;
      while (p < obj.Length && char.IsWhiteSpace(obj[p])) p++;
      if (p >= obj.Length) return "";
      if (obj[p] == '"')
      {
        int q = obj.IndexOf('"', p + 1);
        return q < 0 ? "" : obj.Substring(p + 1, q - p - 1);
      }
      int e = p;
      while (e < obj.Length && obj[e] != ',' && obj[e] != '}') e++;
      return obj.Substring(p, e - p).Trim();
    }

    private void SetProperty(string name, string value)
    {
      GUIPropertyManager.SetProperty("#HNBTecaj." + name, value ?? "");
    }

    private class Rate
    {
      public string Number, Date, Code, Buy, Mid, Sell;
    }
  }
}
