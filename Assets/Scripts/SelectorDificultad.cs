using UnityEngine;
using UnityEngine.UI;

namespace PepeMan
{
    /// <summary>
    /// Barra de dificultad del menú principal (Bajo / Intermedio / Avanzado).
    /// Se arma por código debajo de los botones Jugar y Salir. Se mueve con el mouse
    /// o con las flechas izquierda/derecha cuando está seleccionada.
    /// </summary>
    public class SelectorDificultad : MonoBehaviour
    {
        Slider barra;
        Image relleno;
        Text titulo, descripcion;

        public static SelectorDificultad Crear(Transform panel, Font fuente)
        {
            var go = new GameObject("Selector de dificultad", typeof(RectTransform));
            go.transform.SetParent(panel, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -508f);
            rt.sizeDelta = new Vector2(640f, 140f);
            var s = go.AddComponent<SelectorDificultad>();
            s.Armar(fuente);
            return s;
        }

        void Armar(Font fuente)
        {
            titulo = Texto("Titulo", fuente, 24, FontStyle.Bold, new Vector2(0f, 0f), new Vector2(640f, 32f), TextAnchor.MiddleCenter);

            // --- Barra
            var fondo = Caja("Barra", transform, new Vector2(0f, -44f), new Vector2(440f, 20f), new Color32(30, 36, 54, 255));
            barra = fondo.gameObject.AddComponent<Slider>();

            var areaRelleno = Rt("Area relleno", fondo.transform);
            Estirar(areaRelleno, new Vector2(4f, 4f), new Vector2(-4f, -4f));
            relleno = Caja("Relleno", areaRelleno, Vector2.zero, Vector2.zero, Color.white);

            var areaManija = Rt("Area manija", fondo.transform);
            Estirar(areaManija, new Vector2(12f, 0f), new Vector2(-12f, 0f));
            var manija = Caja("Manija", areaManija, Vector2.zero, new Vector2(26f, 18f), Color.white);
            manija.raycastTarget = true;

            barra.fillRect = (RectTransform)relleno.transform;
            barra.handleRect = (RectTransform)manija.transform;
            barra.targetGraphic = manija;
            barra.direction = Slider.Direction.LeftToRight;
            barra.minValue = 0f;
            barra.maxValue = 2f;
            barra.wholeNumbers = true;
            var colores = barra.colors;
            colores.normalColor = Color.white;
            colores.highlightedColor = new Color32(200, 220, 255, 255);
            colores.selectedColor = new Color32(255, 138, 42, 255);
            colores.pressedColor = new Color32(201, 102, 26, 255);
            barra.colors = colores;
            fondo.raycastTarget = true;

            // --- Marcas
            string[] nombres = { "Bajo", "Intermedio", "Avanzado" };
            for (int i = 0; i < 3; i++)
                Texto("Marca " + nombres[i], fuente, 16, FontStyle.Normal, new Vector2(-208f + i * 208f, -66f), new Vector2(160f, 22f), TextAnchor.MiddleCenter).text = nombres[i];

            descripcion = Texto("Descripcion", fuente, 16, FontStyle.Italic, new Vector2(0f, -94f), new Vector2(640f, 44f), TextAnchor.UpperCenter);
            descripcion.color = new Color(1f, 1f, 1f, 0.8f);

            barra.value = (int)Dificultades.Actual;
            barra.onValueChanged.AddListener(v => { Dificultades.Actual = (Dificultad)Mathf.RoundToInt(v); Refrescar(); });
            Refrescar();
        }

        void Refrescar()
        {
            var d = Dificultades.Actual;
            titulo.text = "Dificultad: " + Dificultades.Nombre(d);
            titulo.color = Dificultades.ColorDe(d);
            relleno.color = Dificultades.ColorDe(d);
            descripcion.text = Dificultades.Descripcion(d);
        }

        // ---------------- Utilidades de UI

        static RectTransform Rt(string nombre, Transform padre)
        {
            var go = new GameObject(nombre, typeof(RectTransform));
            go.transform.SetParent(padre, false);
            return (RectTransform)go.transform;
        }

        static void Estirar(RectTransform rt, Vector2 min, Vector2 max)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = min;
            rt.offsetMax = max;
        }

        static Image Caja(string nombre, Transform padre, Vector2 pos, Vector2 tam, Color color)
        {
            var rt = Rt(nombre, padre);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            if (padre is RectTransform p && p.GetComponent<SelectorDificultad>() != null)
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = tam;
            var im = rt.gameObject.AddComponent<Image>();
            im.color = color;
            im.raycastTarget = false;
            return im;
        }

        Text Texto(string nombre, Font fuente, int tam, FontStyle estilo, Vector2 pos, Vector2 caja, TextAnchor alineacion)
        {
            var rt = Rt(nombre, transform);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = caja;
            var t = rt.gameObject.AddComponent<Text>();
            t.font = fuente;
            t.fontSize = tam;
            t.fontStyle = estilo;
            t.alignment = alineacion;
            t.color = Color.white;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            var sombra = rt.gameObject.AddComponent<Shadow>();
            sombra.effectColor = new Color(0f, 0f, 0f, 0.75f);
            sombra.effectDistance = new Vector2(2f, -2f);
            return t;
        }
    }
}
