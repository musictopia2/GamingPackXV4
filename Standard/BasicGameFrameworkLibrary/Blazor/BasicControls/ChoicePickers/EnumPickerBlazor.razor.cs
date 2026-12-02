
namespace BasicGameFrameworkLibrary.Blazor.BasicControls.ChoicePickers;
public partial class EnumPickerBlazor<E>
    where E : struct, IFastEnumSimple
{
    [Parameter]
    public SimpleEnumPickerVM<E>? ListPicker { get; set; }
    [Parameter]
    public int Rows { get; set; } = 1;
    [Parameter]
    public int Columns { get; set; }


    [Parameter]
    public EnumSize? SizeCategory { get; set; }


    private string GetEnumChooserItemHeight()
    {
        EnumGameLayoutMode layoutMode = ll1.LayoutMode;
        EnumSize size = SizeCategory ?? gg1.ChooserItemHeight;

        return layoutMode switch
        {
            EnumGameLayoutMode.Desktop => size switch
            {
                EnumSize.Standard => "300px",
                EnumSize.Large => "600px",
                _ => "80px"
            },
            EnumGameLayoutMode.Tablet => size switch
            {
                EnumSize.Standard => "200px",
                EnumSize.Large => "400px",
                _ => "60px"
            },
            _ => size switch
            {
                EnumSize.Large => "200px",
                EnumSize.Small => "40px",
                _ => "80px"
            }
        };
    }

    //[Parameter]
    //public string TargetSize { get; set; } = "25vh";
    [Parameter]
    public RenderFragment<BasicPickerData<E>>? ChildContent { get; set; }
    private int TotalRows()
    {
        if (Columns == 0 && Rows == 1)
        {
            return 1;
        }
        if (Columns == 1 && Rows == 1)
        {
            return ListPicker!.ItemList.Count;
        }
        var (_, rows) = SmartRowsColumns();
        return rows;
    }
    private (int columns, int rows) SmartRowsColumns()
    {
        int c;
        int r;
        c = 0;
        r = 0;
        int mc = 0;
        int mr = 0;
        if (Columns < 2)
        {
            mc = 1;
        }
        if (Rows < 2)
        {
            mr = 1;
        }
        foreach (var item in ListPicker!.ItemList)
        {
            if (Columns > 1)
            {
                c++;
                if (c > mc)
                {
                    mc = c;
                }

                if (c > Columns)
                {
                    c = 0;
                    r++;
                    mr = r;
                }
            }
            else
            {
                r++;
                if (r > mr)
                {
                    mr = r;
                }
                if (r > Rows)
                {
                    r = 0;
                    c++;
                    mc = c;
                }
            }
        }
        return (mc, mr);
    }
    private int TotalColumns()
    {
        if (Columns == 0 && Rows == 1)
        {
            return ListPicker!.ItemList.Count;
        }
        if (Columns == 1 && Rows == 1)
        {
            return 1;
        }
        var (columns, _) = SmartRowsColumns();
        return columns;
    }
}