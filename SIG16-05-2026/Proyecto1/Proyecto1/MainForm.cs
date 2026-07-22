using System;
using System.Windows.Forms;

using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;

namespace Proyecto1
{
    public partial class MainForm : Form
    {
        private IMapControl3 m_mapControl = null;
        private string m_mapDocumentName = string.Empty;

        public MainForm()
        {
            InitializeComponent();

            m_mapControl = (IMapControl3)Mapa.Object;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Conectar toolbar al mapa
            axToolbarControl1.SetBuddyControl(Mapa);

            // =========================
            // BOTONES TIPO ARCMAP
            // =========================

            // Abrir MXD
            axToolbarControl1.AddItem(
                "esriControls.ControlsOpenDocCommand");

            // Guardar como
            axToolbarControl1.AddItem(
                "esriControls.ControlsSaveAsDocCommand");

            // Separador
            axToolbarControl1.AddItem(
                "esriControls.ControlsSeparatorTool");

            // Agregar datos
            axToolbarControl1.AddItem(
                "esriControls.ControlsAddDataCommand");

            // Separador
            axToolbarControl1.AddItem(
                "esriControls.ControlsSeparatorTool");

            // Zoom In
            axToolbarControl1.AddItem(
                "esriControls.ControlsMapZoomInTool");

            // Zoom Out
            axToolbarControl1.AddItem(
                "esriControls.ControlsMapZoomOutTool");

            // Pan
            axToolbarControl1.AddItem(
                "esriControls.ControlsMapPanTool");

            // Full Extent
            axToolbarControl1.AddItem(
                "esriControls.ControlsMapFullExtentCommand");

            // Separador
            axToolbarControl1.AddItem(
                "esriControls.ControlsSeparatorTool");

            // Selección
            axToolbarControl1.AddItem(
                "esriControls.ControlsSelectTool");

            // Limpiar selección
            axToolbarControl1.AddItem(
                "esriControls.ControlsClearSelectionCommand");

            // Separador
            axToolbarControl1.AddItem(
                "esriControls.ControlsSeparatorTool");

            // Identify
            axToolbarControl1.AddItem(
                "esriControls.ControlsIdentifyTool");
        }

        private void menuExitApp_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}