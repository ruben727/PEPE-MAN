using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PepeMan
{
    /// <summary>Controla el HUD y las pantallas del Canvas (menú, niveles, intro, pausa, resultados).</summary>
    public class UIManager : MonoBehaviour
    {
        [System.Serializable]
        public class PanelMensaje
        {
            public GameObject raiz;
            public Text titulo;
            public Text cuerpo;
            [Tooltip("Botón que queda seleccionado al abrir la pantalla (para usar Enter)")]
            public Button botonPrincipal;

            public void Mostrar(string t, string c)
            {
                raiz.SetActive(true);
                titulo.text = t;
                cuerpo.text = c;
                Seleccionar(botonPrincipal);
            }
        }

        [Header("HUD")]
        public GameObject hud;
        public Text textoNivel;
        public Image[] corazones;
        public Text textoMandarinas;
        public RectTransform rellenoMandarinas;
        public Text textoCarga;
        public RectTransform rellenoCarga;
        public Image imagenRellenoCarga;
        public Text textoPuntos;
        public Text textoHuesos;
        public Text textoPescados;
        public Text textoCalcetin;
        public GameObject aviso;
        public Text textoAviso;
        public GameObject barraAyuda;

        [Header("Menú principal")]
        public GameObject panelMenuPrincipal;
        public Button botonJugar;
        public Text textoRecord;

        [Header("Selección de niveles")]
        public GameObject panelNiveles;
        public Button[] botonesNivel;
        public Image[] estrellas;
        public GameObject[] candados;
        public Text[] titulosNivel;
        public Text textoInfoNiveles;
        public Sprite estrellaVacia;
        public Sprite estrellaLlena;

        [Header("Pantallas")]
        public PanelMensaje panelIntro;
        public PanelMensaje panelPausa;
        public PanelMensaje panelNivelCompletado;
        public Text textoBotonSiguiente;
        public PanelMensaje panelGameOver;
        public PanelMensaje panelVictoria;

        [Header("Minijuego")]
        public GameObject panelMinijuego;

        float tiempoAviso;

        public static void Seleccionar(Selectable s)
        {
            var es = EventSystem.current;
            if (es == null) return;
            es.SetSelectedGameObject(null);
            if (s != null) es.SetSelectedGameObject(s.gameObject);
        }

        void Update()
        {
            if (tiempoAviso > 0f)
            {
                tiempoAviso -= Time.deltaTime;
                if (tiempoAviso <= 0f) aviso.SetActive(false);
            }
        }

        public void OcultarTodo()
        {
            hud.SetActive(false);
            barraAyuda.SetActive(false);
            panelMenuPrincipal.SetActive(false);
            panelNiveles.SetActive(false);
            panelMinijuego.SetActive(false);
            foreach (var p in new[] { panelIntro, panelPausa, panelNivelCompletado, panelGameOver, panelVictoria })
                p.raiz.SetActive(false);
            Seleccionar(null);
        }

        public void MostrarHud(bool conAyuda)
        {
            hud.SetActive(true);
            barraAyuda.SetActive(conAyuda);
        }

        public void MostrarMenuPrincipal(int record)
        {
            OcultarTodo();
            panelMenuPrincipal.SetActive(true);
            textoRecord.text = "Récord: " + record;
            Seleccionar(botonJugar);
        }

        public void MostrarNiveles(NivelConfig[] niveles, bool[] completados)
        {
            OcultarTodo();
            panelNiveles.SetActive(true);
            for (int i = 0; i < botonesNivel.Length; i++)
            {
                bool existe = i < niveles.Length;
                candados[i].SetActive(!existe);
                estrellas[i].gameObject.SetActive(existe);
                if (existe) estrellas[i].sprite = completados[i] ? estrellaLlena : estrellaVacia;
                titulosNivel[i].text = existe ? niveles[i].titulo : "No disponible";
                botonesNivel[i].image.color = existe ? Color.white : new Color(0.55f, 0.55f, 0.6f);
            }
            textoInfoNiveles.text = "Elige un nivel con las flechas y Enter, o con el mouse.   Esc: volver";
            Seleccionar(botonesNivel[0]);
        }

        public void InfoNiveles(string texto) => textoInfoNiveles.text = texto;

        public void ActualizarHud(int nivel, string titulo, int vidas, int mandarinas, int meta, int puntos,
                                  int huesos, int pescados, bool calcetin, float recarga, int nivelCalcetin)
        {
            textoNivel.text = "Nivel " + nivel + " · " + titulo;
            for (int i = 0; i < corazones.Length; i++)
                corazones[i].color = i < vidas ? Color.white : new Color(1f, 1f, 1f, 0.15f);
            textoMandarinas.text = "Mandarinas " + mandarinas + "/" + meta;
            rellenoMandarinas.anchorMax = new Vector2(meta > 0 ? (float)mandarinas / meta : 0f, 1f);
            textoPuntos.text = "Puntos: " + puntos;
            textoHuesos.text = "x" + huesos;
            textoPescados.text = "x" + pescados;
            if (!calcetin) { textoCalcetin.text = "Nv. " + nivelCalcetin; textoCalcetin.color = new Color(1f, 1f, 1f, 0.6f); }
            else if (recarga > 0f) { textoCalcetin.text = Mathf.CeilToInt(recarga) + " s"; textoCalcetin.color = new Color(1f, 1f, 1f, 0.6f); }
            else { textoCalcetin.text = "¡Listo!"; textoCalcetin.color = new Color32(184, 240, 106, 255); }
        }

        public void ActualizarCarga(int carga, int capacidad)
        {
            float f = capacidad > 0 ? Mathf.Clamp01((float)carga / capacidad) : 0f;
            rellenoCarga.anchorMax = new Vector2(f, 1f);
            imagenRellenoCarga.color = f < 0.7f ? new Color32(107, 214, 107, 255)
                                     : f < 1f ? new Color32(242, 208, 74, 255)
                                     : new Color32(232, 64, 74, 255);
            textoCarga.text = carga + "/" + capacidad;
        }

        public void Aviso(string mensaje)
        {
            textoAviso.text = mensaje;
            aviso.SetActive(true);
            tiempoAviso = 2.8f;
        }
    }
}
