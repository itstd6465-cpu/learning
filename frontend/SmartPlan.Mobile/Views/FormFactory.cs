namespace SmartPlan.Mobile.Views;

// [Lab 3] مصنع نماذج يستخدمه BenchmarkPage لمقارنة تخطيطين:
// 1) متداخل (Nested): بطيء نسبياً لأن لكل صف حاوية HorizontalStackLayout مستقلة.
// 2) مسطّح (Flat Grid): أسرع وأخف لأن كل الصفوف والأعمدة داخل Grid واحد فقط.
public static class FormFactory
{
    // N صفوف تحتاج N + 1 حاويات (عمودي خارجي + أفقي لكل صف)
    public static (View Root, View Last) BuildNested(int rows)
    {
        var outer = new VerticalStackLayout { Spacing = 8, Padding = 16 };
        View last = outer;
        for (int i = 0; i < rows; i++)
        {
            var row = new HorizontalStackLayout { Spacing = 12 };
            row.Children.Add(new Label { Text = $"Field {i + 1}", VerticalOptions = LayoutOptions.Center });
            var entry = new Entry { Placeholder = $"Value {i + 1}" };
            row.Children.Add(entry);
            outer.Children.Add(row);
            last = entry;
        }
        return (outer, last);
    }

    // N صفوف داخل حاوية Grid واحدة فقط (العمود 0 للعنوان والعمود 1 لمربع الإدخال)
    public static (View Root, View Last) BuildFlat(int rows)
    {
        var grid = new Grid { ColumnSpacing = 12, RowSpacing = 8, Padding = 16 };
        grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        View last = grid;
        for (int i = 0; i < rows; i++)
        {
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            grid.Add(new Label { Text = $"Field {i + 1}", VerticalOptions = LayoutOptions.Center }, 0, i);
            var entry = new Entry { Placeholder = $"Value {i + 1}" };
            grid.Add(entry, 1, i);
            last = entry;
        }
        return (grid, last);
    }
}
