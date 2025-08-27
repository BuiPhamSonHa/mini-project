using System.Windows.Controls;

namespace GDevice.Page
{
    /// <summary>
    /// Interaction logic for TruckMonitoringPage.xaml
    /// </summary>
    public partial class TruckMonitoringPage : UserControl
    {
        public TruckMonitoringPage()
        {
            InitializeComponent();
            //Map.AccessToken = "pk.eyJ1IjoiZHVjdHQwNDEwOTQiLCJhIjoiY2wxeGdoMnB3MDFhZTNvbnN2c2hnNnJrNiJ9.FDP1AK2f1CgfFiF_FVjZPA";
            //Map.Styled += Map_Styled;
        }

        //private void Map_Styled(object sender, EventArgs e)
        //{

        //    // Extruding the building polygons to create a 3D map view

        //    // Converted using the JSON to C# anonymous type converter
        //    // source: https://docs.mapbox.com/mapbox-gl-js/example/3d-buildings/
        //    // converter: https://jsfiddle.net/aliashrafx/c7pxomjb/39/

        //    var layers = Map.Invoke.getStyle().layers;
        //    var labelLayerId = "";

        //    // firstly, we get the text layer

        //    foreach (var layer in layers)
        //        if (layer.type == "" || (layer.ContainsKey("layout") && layer.layout.ContainsKey("text-field")))
        //        {
        //            labelLayerId = layer.id;
        //            break;
        //        }

        //    // then we create a new extrusion layer

        //    var obj = new Dictionary<string, object>
        //    {
        //        ["id"] = "3d-buildings",
        //        ["source"] = "composite",
        //        ["source-layer"] = "building",
        //        ["filter"] = new[] { "==", "extrude", "true" },
        //        ["type"] = "fill-extrusion",
        //        ["minzoom"] = 15,
        //        ["paint"] = new Dictionary<string, object>
        //        {
        //            ["fill-extrusion-color"] = "#dfe4ea",
        //            ["fill-extrusion-height"] = new object[] {
        //                "interpolate" ,
        //                new [] { "linear" },
        //                new [] { "zoom" },
        //                14, 0, 15.05,
        //                new [] { "get", "height" }
        //            },
        //            ["fill-extrusion-base"] = new object[] {
        //                "interpolate",
        //                new [] { "linear" },
        //                new [] { "zoom" },
        //                14, 0, 15.05,
        //                new [] { "get", "min_height" }
        //            },
        //            ["fill-extrusion-opacity"] = .6
        //        }
        //    };

        //    // now we add the new layer after text layer

        //    Map.Invoke.AddLayer(obj, labelLayerId);

        //}
    }
}
