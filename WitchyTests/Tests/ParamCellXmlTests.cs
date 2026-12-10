using SoulsFormats;
using WitchyBND.Parsers;
using WitchyFormats;

namespace WitchyTests;

[NonParallelizable]
public class ParamCellXmlTests : TestBase
{
    private const string CommonField = "common";
    private const string VaryingField = "varying";

    public ParamCellXmlTests() : base(location: false, parallel: false)
    {
    }

    [Test]
    public void RoundTripPreservesCellsWhenDefaultsAreDisabled()
    {
        // A threshold of zero requires every value to be written into its row.
        AssertCellRoundTrip(WPARAM.CellStyle.Attribute, 0f);
    }

    [Test]
    public void RoundTripPreservesCsvColumnOrder()
    {
        // Keep defaults enabled to exercise a leading column that qualifies for omission.
        AssertCellRoundTrip(WPARAM.CellStyle.CSV, 1f);
    }

    // Generate enough rows to reach the XML writer's minimum omission count of 100.
    private void AssertCellRoundTrip(WPARAM.CellStyle style, float threshold)
    {
        const int rowCount = 101;
        var param = new FsParam(new PARAMDEF
        {
            ParamType = "WITCHY_TEST_PARAM_CELL_ST",
            Fields =
            [
                new PARAMDEF.Field { InternalName = CommonField, DisplayType = PARAMDEF.DefType.s32, ArrayLength = 1 },
                new PARAMDEF.Field { InternalName = VaryingField, DisplayType = PARAMDEF.DefType.s32, ArrayLength = 1 }
            ]
        });

        // A constant first column qualifies for omission while the second column varies.
        for (int index = 0; index < rowCount; index++)
        {
            var row = new FsParam.Row(index, "Row", param);
            row[CommonField]!.Value.SetValue(7);
            row[VaryingField]!.Value.SetValue(40 + index % 2);
            param.AddRow(row);
        }

        var result = SyntheticParamRoundTrip.Run(param, _gameService, style, threshold);

        Assert.That(result.Rows.Select(ReadCells), Is.EqualTo(param.Rows.Select(ReadCells)));
    }

    // Read the fields by name to detect values that moved to a different column.
    private static (int Common, int Varying) ReadCells(FsParam.Row row)
    {
        return ((int)row[CommonField]!.Value.Value, (int)row[VaryingField]!.Value.Value);
    }
}
