using System.Collections.Generic;

namespace RMS.Web.ViewModels
{
    public class DatePickerViewModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public string Label { get; set; }
        public string Placeholder { get; set; } = "Chọn ngày...";
        public bool Required { get; set; } = false;
        public string MinDate { get; set; }
        public string MaxDate { get; set; }
        public bool EnableTime { get; set; } = false;
        public string DateFormat { get; set; } = "d/m/Y";
        public string AltFormat { get; set; } = "d/m/Y";
        public string Class { get; set; } = "";
        public string HelpText { get; set; } = "";
    }

    public class DropdownItemViewModel
    {
        public string Value { get; set; }
        public string Text { get; set; }
        public string Icon { get; set; }
        public string Subtext { get; set; }
        public bool Selected { get; set; }
        public bool Disabled { get; set; }
    }

    public class DropdownViewModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Label { get; set; }
        public string Placeholder { get; set; } = "-- Chọn một mục --";
        public string SelectedValue { get; set; }
        public bool Required { get; set; } = false;
        public bool Searchable { get; set; } = true;
        public bool AutoSubmit { get; set; } = false;
        public string Size { get; set; } = "md"; // "sm" | "md"
        public string Icon { get; set; } = "";
        public string Class { get; set; } = "";
        public string HelpText { get; set; } = "";
        /// <summary>Tên biến AlpineJS ở component cha để đồng bộ 2 chiều (VD: "selectedUser.role").</summary>
        public string AlpineModel { get; set; } = "";
        /// <summary>URL API JSON trả về [{ value, text, subtext }] khi tìm kiếm từ khóa (cho danh sách lớn).</summary>
        public string RemoteUrl { get; set; } = "";
        public List<DropdownItemViewModel> Items { get; set; } = new List<DropdownItemViewModel>();
    }
}
