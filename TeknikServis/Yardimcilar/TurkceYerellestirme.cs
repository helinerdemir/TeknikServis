using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;

namespace TeknikServis.Yardimcilar
{
    /// <summary>DevExpress'in hazır İngilizce metinlerini (arama paneli, mesaj kutusu butonları) Türkçeleştirir.</summary>
    public static class TurkceYerellestirme
    {
        public static void Uygula()
        {
            Localizer.Active = new EditorTurkce();
            GridLocalizer.Active = new GridTurkce();
        }

        private class EditorTurkce : Localizer
        {
            public override string GetLocalizedString(StringId id)
            {
                switch (id)
                {
                    case StringId.XtraMessageBoxOkButtonText: return "Tamam";
                    case StringId.XtraMessageBoxCancelButtonText: return "İptal";
                    case StringId.XtraMessageBoxYesButtonText: return "Evet";
                    case StringId.XtraMessageBoxNoButtonText: return "Hayır";
                    default: return base.GetLocalizedString(id);
                }
            }
        }

        private class GridTurkce : GridLocalizer
        {
            public override string GetLocalizedString(GridStringId id)
            {
                switch (id)
                {
                    case GridStringId.FindControlFindButton: return "Bul";
                    case GridStringId.FindControlClearButton: return "Temizle";
                    case GridStringId.FindNullPrompt: return "Aramak için yazın...";
                    case GridStringId.GridGroupPanelText: return "Gruplamak için bir sütun başlığını buraya sürükleyin";
                    default: return base.GetLocalizedString(id);
                }
            }
        }
    }
}
