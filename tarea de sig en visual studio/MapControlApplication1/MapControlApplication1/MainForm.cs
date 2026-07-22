using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using ESRI.ArcGIS.Display;
using ESRI.ArcGIS.Geometry;
using ESRI.ArcGIS.SystemUI;
using System;
using System.Windows.Forms;

namespace MapControlApplication1
{
    public sealed partial class MainForm : Form
    {
        #region Variables privadas
        private IMapControl3 m_mapControl = null;
        private string m_drawMode = "";
        private INewLineFeedback m_lineFeedback = null;
        private INewPolygonFeedback m_polygonFeedback = null;
        private DateTime m_lastClick = DateTime.MinValue;
        #endregion

        public MainForm()
        {
            InitializeComponent();
            axMapControl1.OnMouseMove += new IMapControlEvents2_Ax_OnMouseMoveEventHandler(axMapControl1_OnMouseMove);
            axMapControl1.OnMapReplaced += new IMapControlEvents2_Ax_OnMapReplacedEventHandler(axMapControl1_OnMapReplaced);
            axMapControl1.OnMouseDown += new IMapControlEvents2_Ax_OnMouseDownEventHandler(axMapControl1_OnMouseDown);
            
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            m_mapControl = (IMapControl3)axMapControl1.Object;
            axToolbarControl1.SetBuddyControl(axMapControl1.Object);
            axTOCControl1.SetBuddyControl(axMapControl1.Object);
            statusBarXY.Text = "Listo";
        }

        #region Eventos del MapControl

        private void axMapControl1_OnMouseMove(object sender, IMapControlEvents2_OnMouseMoveEvent e)
        {
            statusBarXY.Text = string.Format("X: {0}   Y: {1}",
                e.mapX.ToString("#######.##"),
                e.mapY.ToString("#######.##"));

            if (m_drawMode == "linea" && m_lineFeedback != null)
            {
                ESRI.ArcGIS.Geometry.IPoint p = new ESRI.ArcGIS.Geometry.PointClass();
                p.X = e.mapX; p.Y = e.mapY;
                m_lineFeedback.MoveTo(p);
            }
            if (m_drawMode == "poligono" && m_polygonFeedback != null)
            {
                ESRI.ArcGIS.Geometry.IPoint p = new ESRI.ArcGIS.Geometry.PointClass();
                p.X = e.mapX; p.Y = e.mapY;
                m_polygonFeedback.MoveTo(p);
            }
        }

        private void axMapControl1_OnMouseDown(object sender, IMapControlEvents2_OnMouseDownEvent e)
        {
            if (e.button == 1)
            {
                // Detectar doble clic
                TimeSpan tiempoEntreClicks = DateTime.Now - m_lastClick;
                bool esDobleClick = tiempoEntreClicks.TotalMilliseconds < SystemInformation.DoubleClickTime;
                m_lastClick = DateTime.Now;

                if (esDobleClick)
                {
                    // Terminar dibujo de línea o polígono
                    if (m_drawMode == "linea" && m_lineFeedback != null)
                    {
                        IPolyline linea = m_lineFeedback.Stop();
                        m_lineFeedback = null;
                        if (linea != null) DibujarLinea(linea);
                    }
                    else if (m_drawMode == "poligono" && m_polygonFeedback != null)
                    {
                        IPolygon poligono = m_polygonFeedback.Stop();
                        m_polygonFeedback = null;
                        if (poligono != null) DibujarPoligono(poligono);
                    }
                    return; // No procesar como clic simple
                }

                // Lógica de clic simple (igual que antes)
                ESRI.ArcGIS.Geometry.IPoint punto = new ESRI.ArcGIS.Geometry.PointClass();
                punto.X = e.mapX;
                punto.Y = e.mapY;

                if (m_drawMode == "punto")
                {
                    DibujarPunto(punto);
                }
                else if (m_drawMode == "linea")
                {
                    if (m_lineFeedback == null)
                    {
                        m_lineFeedback = (INewLineFeedback)new NewLineFeedbackClass();
                        ((IDisplayFeedback)m_lineFeedback).Display = m_mapControl.ActiveView.ScreenDisplay;
                        m_lineFeedback.Start(punto);
                    }
                    else
                    {
                        m_lineFeedback.AddPoint(punto);
                    }
                }
                else if (m_drawMode == "poligono")
                {
                    if (m_polygonFeedback == null)
                    {
                        m_polygonFeedback = new NewPolygonFeedbackClass();
                        ((IDisplayFeedback)m_polygonFeedback).Display = m_mapControl.ActiveView.ScreenDisplay;
                        m_polygonFeedback.Start(punto);
                    }
                    else
                    {
                        m_polygonFeedback.AddPoint(punto);
                    }
                }
            }
        }

        /*private void axMapControl1_OnDblClick(object sender, EventArgs e)
        {
            if (m_drawMode == "linea" && m_lineFeedback != null)
            {
                IPolyline linea = m_lineFeedback.Stop();
                m_lineFeedback = null;
                if (linea != null) DibujarLinea(linea);
            }
            else if (m_drawMode == "poligono" && m_polygonFeedback != null)
            {
                IPolygon poligono = m_polygonFeedback.Stop();
                m_polygonFeedback = null;
                if (poligono != null) DibujarPoligono(poligono);
            }
        }*/

        private void axMapControl1_OnMapReplaced(object sender, IMapControlEvents2_OnMapReplacedEvent e)
        {
            statusBarXY.Text = "Mapa cargado correctamente";
        }

        #endregion

        #region Métodos de dibujo

        private void DibujarPunto(ESRI.ArcGIS.Geometry.IPoint punto)
        {
            ISimpleMarkerSymbol sym = new SimpleMarkerSymbolClass();
            IRgbColor color = new RgbColorClass();
            color.Red = 255; color.Green = 0; color.Blue = 0;
            sym.Color = color; sym.Size = 8;
            sym.Style = esriSimpleMarkerStyle.esriSMSCircle;

            IMarkerElement elem = new MarkerElementClass();
            elem.Symbol = sym;
            IElement element = (IElement)elem;
            element.Geometry = (IGeometry)punto;

            IGraphicsContainer gc = (IGraphicsContainer)m_mapControl.Map;
            gc.AddElement(element, 0);
            m_mapControl.ActiveView.PartialRefresh(esriViewDrawPhase.esriViewGraphics, null, null);
        }

        private void DibujarLinea(IPolyline linea)
        {
            ISimpleLineSymbol sym = new SimpleLineSymbolClass();
            IRgbColor color = new RgbColorClass();
            color.Red = 0; color.Green = 0; color.Blue = 255;
            sym.Color = color; sym.Width = 2;

            ILineElement elem = new LineElementClass();
            elem.Symbol = sym;
            IElement element = (IElement)elem;
            element.Geometry = linea;

            IGraphicsContainer gc = (IGraphicsContainer)m_mapControl.Map;
            gc.AddElement(element, 0);
            m_mapControl.ActiveView.PartialRefresh(esriViewDrawPhase.esriViewGraphics, null, null);
        }

        private void DibujarPoligono(IPolygon poligono)
        {
            ISimpleFillSymbol sym = new SimpleFillSymbolClass();
            IRgbColor color = new RgbColorClass();
            color.Red = 0; color.Green = 200; color.Blue = 0;
            sym.Color = color;
            sym.Style = esriSimpleFillStyle.esriSFSSolid;

            IFillShapeElement elem = new PolygonElementClass();
            elem.Symbol = sym;
            IElement element = (IElement)elem;
            element.Geometry = poligono;

            IGraphicsContainer gc = (IGraphicsContainer)m_mapControl.Map;
            gc.AddElement(element, 0);
            m_mapControl.ActiveView.PartialRefresh(esriViewDrawPhase.esriViewGraphics, null, null);
        }

        #endregion

        #region Botones de dibujo

        private void btnPunto_Click(object sender, EventArgs e)
        {
            m_drawMode = "punto";
            statusBarXY.Text = "Modo: Punto — Clic en el mapa";
        }

        private void btnLinea_Click(object sender, EventArgs e)
        {
            m_drawMode = "linea";
            m_lineFeedback = null;
            statusBarXY.Text = "Modo: Línea — Clic para vértices, doble clic para terminar";
        }

        private void btnPoligono_Click(object sender, EventArgs e)
        {
            m_drawMode = "poligono";
            m_polygonFeedback = null;
            statusBarXY.Text = "Modo: Polígono — Clic para vértices, doble clic para terminar";
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            IGraphicsContainer gc = (IGraphicsContainer)m_mapControl.Map;
            gc.DeleteAllElements();
            m_mapControl.ActiveView.Refresh();
            m_drawMode = "";
            statusBarXY.Text = "Gráficos eliminados";
        }

        #endregion

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
        }

        private void axTOCControl1_OnMouseDown(object sender, ITOCControlEvents_OnMouseDownEvent e)
        {

        }

        private void btnPantalla_Click(object sender, EventArgs e)
        {
            axMapControl1.Extent = axMapControl1.FullExtent;
            axMapControl1.Refresh();
        }

        private void btnZoomIn_Click(object sender, EventArgs e)
        {
            ICommand command = new ControlsMapZoomInFixedCommandClass();
            command.OnCreate(m_mapControl.Object);
            command.OnClick();
        }

        private void btnZoomOut_Click(object sender, EventArgs e)
        {
            ICommand command = new ControlsMapZoomOutFixedCommandClass();
            command.OnCreate(m_mapControl.Object);
            command.OnClick();
        }

        private void btnMover_Click(object sender, EventArgs e)
        {
            ICommand command = new ControlsMapPanToolClass();
            command.OnCreate(m_mapControl.Object);
            axMapControl1.CurrentTool = (ITool)command;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnZoomInp_Click(object sender, EventArgs e)
        {
            ICommand command = new ControlsMapZoomInToolClass();
            command.OnCreate(m_mapControl.Object);
            axMapControl1.CurrentTool = (ITool)command;
        }

        private void btnZoomOutt_Click(object sender, EventArgs e)
        {
            ICommand command = new ControlsMapZoomOutToolClass();
            command.OnCreate(m_mapControl.Object);
            axMapControl1.CurrentTool = (ITool)command;
        }

    }
}
