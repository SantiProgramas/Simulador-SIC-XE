using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Practica03
{
    public partial class Form1 : Form
    {
        string fileopen;//donde se guardan los datos
        string diropen; //ubicacion de carga
        string filesave;//ubicacion de donde se guardara
        string fileEND; //datos que se van a guardar
        int cpnum = 0;
        int incrementocp = 0;
        public int control = 0;
        public string lastdircontrol = "";
        public string codetext1 = "--------";
        public string codetext2 = "simple";
        public string codetext3 = "indirecto";
        public string codetext4 = "inmediato";
        public string inmediato = "#";
        public string indirecto = "@";
        public string error1 = "Error: sintaxis";
        public string error2 = "Error: etiqueta duplicada";
        public string error3 = "Error: instruccion no existe";
        public string formato1 = "formato1";
        public string formato2 = "formato2";
        public string formato3 = "formato3";
        public string formato4 = "formato4";
        public string errorobjeto1 = "Error no encontrado en TABSIM";
        public string errorobjeto2 = "Error operando fuera de rango";
        public string errorobjeto3 = "Error modo de direccionamiento no existe";
        public string errorobjeto4 = "Error No es realtivo al contador o a la base";
        String[] banderas = { "A", "B", "X", "F", "T" };
        public int bloqueactual = 0;
        string[] etiquetatamsim = { };
        string[] instruccionesformat1 = { "NORM", "FLOAT", "SIO", "FIX", "TIO", "HIO" };
        string[] instruccionesformat2 = { "TIXR", "CLEAR", "MULR", "ADDR", "DIVR", "SUBR", "COMPR", "RMO", "SHIFTR", "SHIFTL", "SVC" };
        string[] instruccionesformat3 = { "WD", "JEQ", "SSK", "SUBF", "ADD", "OR", "MUL", "COMP", "COMPF", "DIV", "DIVF", "JSUB", "JGT", "LDF",
                                          "LDA", "LDB", "LDCH", "LDS", "LDT", "LDL", "LDX", "LPS", "J", "JLT", "RD", "STB", "STA", "STCH", "STF", "STSW",
                                          "STT", "STX", "STL", "STI", "MULF", "TIX", "TIO", "SUB", "RSUB", "@NORM", "@FLOAT", "@SIO", "@FIX", "@TIO", "@HIO", "@TIXR", "@CLEAR", "@MULR", "@ADDR", "@DIVR", "@SUBR", "@COMPR", "@RMO", "@SHIFTR",
                                        "@SHIFTL", "@SVC", "@WD", "@JEQ", "@SSK", "@SUBF", "@ADD", "@OR", "@MUL", "@COMP", "@COMPF", "@DIV", "@DIVF", "@JSUB", "@JGT", "@LDF", "@LDA", "@LDB", "@LDCH",
                                        "@LDS", "@LDT", "@LDL", "@LDX", "@LPS", "@J", "@JLT", "@RD", "@STB", "@STA", "@STCH", "@STF", "@STSW", "@STT", "@STL", "@STI", "@MULF", "@TIX", "@RSUB", "@ADDF", "@RESB", "@WORD", "@BYTE",
                                        "@BASE", "@RESW", "@END", "#NORM", "#FLOAT", "#SIO", "#FIX", "#TIO", "#HIO", "#TIXR", "#CLEAR", "#MULR", "#ADDR", "#DIVR", "#SUBR", "#COMPR", "#RMO", "#SHIFTR", "#SHIFTL", "#SVC",
                                        "#WD", "#JEQ", "#SSK", "#SUBF", "#ADD", "#OR", "#MUL", "#COMP", "#COMPF", "#DIV", "#DIVF", "#JSUB", "#JGT", "#LDF", "#LDA", "#LDB", "#LDCH", "#LDS", "#LDT", "#LDL", "#LDX", "#LPS", "#J", "#JLT",
                                        "#RD", "#STB", "#STA", "#STCH", "#STF", "#STSW", "#STT", "#STL", "#STI", "#MULF", "#TIX", "#RSUB", "#ADDF", "#RESB", "#WORD", "#BYTE", "#BASE", "#RESW", "#END" };
        string[] instruccionesformat4 = { "+WD", "+JEQ", "+SSK", "+SUBF", "+ADD", "+OR", "+MUL", "+COMP", "+COMPF",
                                            "+DIV", "+DIVF", "+JSUB", "+JGT", "+LDF", "+LDA", "+LDB", "+LDCH", "+LDS",
                                            "+LDT", "+LDL", "+LDX", "+LPS", "+J", "+JLT", "+RD", "+STB", "+STA", "+STCH", "+STF",
                                            "+STSW", "+STT", "+STX", "+STL", "+STI", "+MULF", "+TIX", "+TIO", "+SUB", "+RSUB" };
        String[] CODOD ={ "CSECT", "EXTDEF", "EXTREF", "EQU", "USE", "ORG", "NORM", "FLOAT", "SIO", "FIX", "TIO", "HIO", "TIXR", "CLEAR", "MULR", "ADDR", "DIVR",
                                        "SUBR", "COMPR", "RMO", "SHIFTR", "SHIFTL", "SVC", "WD", "JEQ", "SSK", "SUBF", "ADD",
                                        "OR", "MUL", "COMP", "COMPF", "DIV", "DIVF", "JSUB", "JGT", "LDF", "LDA", "LDB",
                                        "LDCH", "LDS", "LDT", "LDL", "LDX", "LPS", "J", "JLT", "RD", "STB", "STA", "STCH",
                                        "STF", "STSW", "STT", "STL", "STI", "MULF", "TIX", "RSUB", "ADDF", "RESB", "WORD", "BYTE", "BASE", "RESW", "END",
                                        "+NORM", "+FLOAT", "+SIO", "+FIX", "+TIO", "+HIO", "+TIXR", "+CLEAR", "+MULR", "+ADDR", "+DIVR", "+SUBR", "+COMPR",
                                        "+RMO", "+SHIFTR", "+SHIFTL", "+SVC", "+WD", "+JEQ", "+SSK", "+SUBF", "+ADD", "+OR", "+MUL", "+COMP", "+COMPF", "+DIV",
                                        "+DIVF", "+JSUB", "+JGT", "+LDF", "+LDA", "+LDB", "+LDCH", "+LDS", "+LDT", "+LDL", "+LDX", "+LPS", "+J", "+JLT", "+RD", "+STB",
                                        "+STA", "+STCH", "+STF", "+STSW", "+STT", "+STL", "+STI", "+MULF", "+TIX", "+RSUB", "+ADDF", "+RESB", "+WORD", "+BYTE", "+BASE", "+RESW", "+END",
                                        "@NORM", "@FLOAT", "@SIO", "@FIX", "@TIO", "@HIO", "@TIXR", "@CLEAR", "@MULR", "@ADDR", "@DIVR", "@SUBR", "@COMPR", "@RMO", "@SHIFTR",
                                        "@SHIFTL", "@SVC", "@WD", "@JEQ", "@SSK", "@SUBF", "@ADD", "@OR", "@MUL", "@COMP", "@COMPF", "@DIV", "@DIVF", "@JSUB", "@JGT", "@LDF", "@LDA", "@LDB", "@LDCH",
                                        "@LDS", "@LDT", "@LDL", "@LDX", "@LPS", "@J", "@JLT", "@RD", "@STB", "@STA", "@STCH", "@STF", "@STSW", "@STT", "@STL", "@STI", "@MULF", "@TIX", "@RSUB", "@ADDF", "@RESB", "@WORD", "@BYTE",
                                        "@BASE", "@RESW", "@END", "#NORM", "#FLOAT", "#SIO", "#FIX", "#TIO", "#HIO", "#TIXR", "#CLEAR", "#MULR", "#ADDR", "#DIVR", "#SUBR", "#COMPR", "#RMO", "#SHIFTR", "#SHIFTL", "#SVC",
                                        "#WD", "#JEQ", "#SSK", "#SUBF", "#ADD", "#OR", "#MUL", "#COMP", "#COMPF", "#DIV", "#DIVF", "#JSUB", "#JGT", "#LDF", "#LDA", "#LDB", "#LDCH", "#LDS", "#LDT", "#LDL", "#LDX", "#LPS", "#J", "#JLT",
                                        "#RD", "#STB", "#STA", "#STCH", "#STF", "#STSW", "#STT", "#STL", "#STI", "#MULF", "#TIX", "#RSUB", "#ADDF", "#RESB", "#WORD", "#BYTE", "#BASE", "#RESW", "#END"
                                      };
        public Form1()
        {
            InitializeComponent();
        }

        private void ActualizarTamanioPrograma()
        {
            // 1. Verificar que hay bloques
            if (dataGridView3.Rows.Count == 0)
            {
                VALORCP.Text = "Tamaño del programa: 000000";
                return;
            }

            // 2. Obtener el último bloque (fila)
            DataGridViewRow ultimoBloque = dataGridView3.Rows[dataGridView3.Rows.Count - 2];

            // 3. Obtener valores (con validación)
            string dirRelativaStr = ultimoBloque.Cells["DIRINICIO"].Value?.ToString() ?? "0";
            string sizeBloqueStr = ultimoBloque.Cells["SIZEBLOQUE"].Value?.ToString() ?? "0";

            // 4. Calcular tamaño total
            if (int.TryParse(dirRelativaStr, NumberStyles.HexNumber, null, out int dirRelativa) &&
                int.TryParse(sizeBloqueStr, NumberStyles.HexNumber, null, out int sizeBloque))
            {
                int tamanioTotal = dirRelativa + sizeBloque;
                VALORCP.Text = $"Tamaño del programa: {tamanioTotal:X6}";
            }
            else
            {
                VALORCP.Text = "Tamaño del programa: Error";
            }
        }

        private void CalcularDireccionesRelativas()
        {
            // Agrupar bloques por sección de control (campo CONTROL)
            var bloquesPorSeccion = dataGridView3.Rows
                .Cast<DataGridViewRow>()
                .Where(r => r.Cells["CONTROLBLOQUE"]?.Value != null)
                .GroupBy(r => r.Cells["CONTROLBLOQUE"].Value.ToString())
                .OrderBy(g => int.Parse(g.Key));

            foreach (var seccion in bloquesPorSeccion)
            {
                int direccionAcumulada = 0;

                // Ordenar bloques por número dentro de la sección
                var bloquesOrdenados = seccion
                    .OrderBy(r => int.Parse(r.Cells["NUMEROBLOQUE"].Value?.ToString() ?? "0"));

                // Procesar cada bloque en la sección
                foreach (var bloqueRow in bloquesOrdenados)
                {
                    // Si es el bloque "Por omision", establecer dirección 0
                    if (bloqueRow.Cells["NAMEBLOQUE"].Value?.ToString() == "Por omision")
                    {
                        bloqueRow.Cells["DIRINICIO"].Value = "000000";

                        // Obtener tamaño del bloque "Por omision"
                        if (bloqueRow.Cells["SIZEBLOQUE"]?.Value != null &&
                            int.TryParse(bloqueRow.Cells["SIZEBLOQUE"].Value.ToString(), NumberStyles.HexNumber, null, out int tamanoOmision))
                        {
                            direccionAcumulada = tamanoOmision;
                        }
                        continue;
                    }

                    // Para otros bloques, asignar dirección acumulada
                    bloqueRow.Cells["DIRINICIO"].Value = direccionAcumulada.ToString("X6");

                    // Acumular tamaño para siguiente bloque
                    if (bloqueRow.Cells["SIZEBLOQUE"]?.Value != null &&
                        int.TryParse(bloqueRow.Cells["SIZEBLOQUE"].Value.ToString(), NumberStyles.HexNumber, null, out int tamano))
                    {
                        direccionAcumulada += tamano;
                    }
                }

                // Actualizar tamaño de sección en dataGridView5
                actualizartamsecccion(direccionAcumulada.ToString("X6"), seccion.Key);
            }
        }
        private void CalcularTamanosBloques()
        {
            // Agrupar bloques por sección de control
            var bloquesPorSeccion = dataGridView3.Rows
                .Cast<DataGridViewRow>()
                .Where(r => r.Cells["CONTROLBLOQUE"]?.Value != null)
                .GroupBy(r => r.Cells["CONTROLBLOQUE"].Value.ToString())
                .OrderBy(g => int.Parse(g.Key));

            foreach (var seccion in bloquesPorSeccion)
            {
                // Procesar cada bloque en la sección de control
                foreach (DataGridViewRow bloqueRow in seccion)
                {
                    // Validación segura de la fila del bloque
                    if (bloqueRow.Cells["NUMEROBLOQUE"]?.Value == null) continue;

                    if (!int.TryParse(bloqueRow.Cells["NUMEROBLOQUE"].Value.ToString(), out int numBloque)) continue;

                    // Obtener CP inicial del bloque actual en esta sección de control
                    string primerCP = ObtenerPrimerCPDelBloque(numBloque, int.Parse(seccion.Key)) ?? "000000";

                    // Obtener CP final e incremento del bloque actual en esta sección de control
                    var (ultimoCP, incremento) = ObtenerUltimoCPYIncrementoDelBloque(numBloque, int.Parse(seccion.Key));
                    ultimoCP = ultimoCP ?? primerCP;
                    incremento = incremento > 0 ? incremento : 0;

                    // Calcular tamaño
                    if (int.TryParse(primerCP, NumberStyles.HexNumber, null, out int inicio) &&
                        int.TryParse(ultimoCP, NumberStyles.HexNumber, null, out int fin))
                    {
                        int tamano = (fin + incremento) - inicio;

                        // Actualizar la tabla de bloques
                        if (bloqueRow.Cells["INICIOBLOQUE"] != null)
                            bloqueRow.Cells["INICIOBLOQUE"].Value = primerCP;

                        if (bloqueRow.Cells["FINBLOQUE"] != null)
                            bloqueRow.Cells["FINBLOQUE"].Value = ultimoCP;

                        if (bloqueRow.Cells["SIZEBLOQUE"] != null)
                            bloqueRow.Cells["SIZEBLOQUE"].Value = tamano.ToString("X6");
                    }
                }
            }
        }
        private (string cp, int incremento) ObtenerUltimoCPYIncrementoDelBloque(int numBloque, int controlSeccion)
        {
            // Buscar la última instrucción que no sea USE en la sección de control especificada
            for (int i = dataGridView1.Rows.Count - 1; i >= 0; i--)
            {
                DataGridViewRow fila = dataGridView1.Rows[i];

                if (fila.Cells["BLOQUE"]?.Value?.ToString() != numBloque.ToString()) continue;
                if (fila.Cells["INSTRUCCION"]?.Value?.ToString() == "USE") continue;

                // Verificar que pertenezca a la sección de control correcta
                if (fila.Cells["SECCION"]?.Value?.ToString() != controlSeccion.ToString()) continue;

                string cp = fila.Cells["CP"]?.Value?.ToString();
                int incremento = CalcularIncrementoInstruccion(fila);

                return (cp, incremento);
            }

            return (null, 0);
        }
        private string ObtenerPrimerCPDelBloque(int numBloque, int controlSeccion)
        {
            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                if (fila.Cells["BLOQUE"]?.Value?.ToString() == numBloque.ToString() &&
                    fila.Cells["CP"]?.Value != null &&
                    fila.Cells["SECCION"]?.Value?.ToString() == controlSeccion.ToString())
                {
                    return fila.Cells["CP"].Value.ToString();
                }
            }
            return null;
        }

        private (string cp, int incremento) ObtenerUltimoCPYIncrementoDelBloque(string nombreBloque)
        {
            int? numeroBloque = null;

            // Primero obtener el número del bloque
            foreach (DataGridViewRow row in dataGridView3.Rows)
            {
                if (row.Cells["NAMEBLOQUE"].Value?.ToString() == nombreBloque)
                {
                    if (int.TryParse(row.Cells["NUMEROBLOQUE"].Value?.ToString(), out int num))
                    {
                        numeroBloque = num;
                        break;
                    }
                }
            }

            if (!numeroBloque.HasValue) return (null, 0);

            // Buscar en el código fuente la última instrucción de este bloque
            for (int i = dataGridView1.Rows.Count - 1; i >= 0; i--)
            {
                DataGridViewRow fila = dataGridView1.Rows[i];
                if (fila.Cells["BLOQUE"].Value?.ToString() == numeroBloque.Value.ToString())
                {
                    string cp = fila.Cells["CP"].Value?.ToString();
                    int incremento = CalcularIncrementoInstruccion(fila);
                    return (cp, incremento);
                }
            }

            return ("000000", 0);
        }

        private int CalcularIncrementoInstruccion(DataGridViewRow fila)
        {
            string formato = fila.Cells["FORMATO"].Value?.ToString();
            string instruccion = fila.Cells["INSTRUCCION"].Value?.ToString();
            string operando = fila.Cells["OPERANDO"].Value?.ToString();

            // Aquí replicamos toda la lógica de incremento que tienes en tu función principal
            if (instruccion == "RESW")
            {
                if (int.TryParse(operando, out int value)) return value * 3;
                if (operando?.EndsWith("H") == true &&
                    int.TryParse(operando.Substring(0, operando.Length - 1), NumberStyles.HexNumber, null, out int hexValue))
                    return hexValue * 3;
            }
            else if (instruccion == "RESB")
            {
                if (int.TryParse(operando, out int value)) return value;
                if (operando?.EndsWith("H") == true &&
                    int.TryParse(operando.Substring(0, operando.Length - 1), NumberStyles.HexNumber, null, out int hexValue))
                    return hexValue;
            }
            else if (instruccion == "WORD") return 3;
            else if (instruccion == "BYTE")
            {
                if (operando?.StartsWith("C'") == true && operando.EndsWith("'"))
                    return operando.Length - 3;
                if (operando?.StartsWith("X'") == true && operando.EndsWith("'"))
                    return (operando.Length - 3 + 1) / 2; // Redondeo hacia arriba para bytes incompletos
            }
            else if(formato == formato1)
            {
                return 1;
            }
            else if(formato == formato2)
            {
                return 2;
            }
            else if(formato == formato3)
            {
                return 3;
            }
            else if (formato == formato4)
            {
                return 4;
            }

            return 0; // Default para instrucciones que no incrementan
        }

        private int ObtenerSiguienteNumeroBloque()
        {
            int maxBloque = -1;

            foreach (DataGridViewRow row in dataGridView3.Rows)
            {
                if (row.Cells["NUMEROBLOQUE"].Value != null &&
                    int.TryParse(row.Cells["NUMEROBLOQUE"].Value.ToString(), out int current))
                {
                    if (current > maxBloque) maxBloque = current;
                }
            }

            return maxBloque + 1;
        }
        private string ObtenerNumeroBloque(string nombreBloque)
        {
            foreach (DataGridViewRow row in dataGridView3.Rows)
            {
                if (row.Cells["NAMEBLOQUE"].Value?.ToString() == nombreBloque)
                {
                    return row.Cells["NUMEROBLOQUE"].Value?.ToString();
                }
            }
            return null;
        }

        public string EvaluarEQU(string expresion)
        {
            string expresionTransformada = TransformarExpresion(expresion);
            if (expresionTransformada != "Error")
            {
                return EvaluarExpresionMatematica(expresionTransformada);
            }
            return "Error";
        }

        private string TransformarExpresion(string expresion)
        {
            List<string> tokens = Tokenizar(expresion);
            List<string> valores = new List<string>();

            foreach (string token in tokens)
            {
                if (EsOperador(token) || token == "(" || token == ")")
                {
                    valores.Add(token); // Mantiene operadores y paréntesis
                }
                else if (EsConstante(token, out int valorConstante))
                {
                    valores.Add(valorConstante.ToString()); // Mantiene valores en decimal para evaluación
                }
                else if (EsSimbolo(token, out int valorSimbolo))
                {
                    valores.Add(valorSimbolo.ToString());
                }
                else
                {
                    return "Error";
                }
            }

            return string.Join(" ", valores);
        }

        private List<string> Tokenizar(string expresion)
        {
            return new List<string>(Regex.Split(expresion, @"([\+\-\*/\(\)])").Where(t => !string.IsNullOrWhiteSpace(t)));
        }

        private bool EsOperador(string token)
        {
            return token == "+" || token == "-" || token == "*" || token == "/";
        }

        private bool EsConstante(string token, out int valor)
        {
            if (token.EndsWith("H"))
            {
                token = token.TrimEnd('H');
            }
            if (int.TryParse(token, out valor)) return true;
            if (token.StartsWith("0x", StringComparison.OrdinalIgnoreCase) &&
                int.TryParse(token.Substring(2), System.Globalization.NumberStyles.HexNumber, null, out valor)) return true;
            valor = 0;
            return false;
        }

        private bool EsSimbolo(string token, out int valor)
        {
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.Cells[0].Value?.ToString() == token) // Supone que el símbolo está en la primera columna
                {
                    valor = Convert.ToInt32(row.Cells[1].Value.ToString(), 16); // Valor en hex, convertir a decimal
                    return true;
                }
            }
            valor = 0;
            return false;
        }

        private string EvaluarExpresionMatematica(string expresion)
        {
            DataTable dt = new DataTable();
            int resultado = Convert.ToInt32(dt.Compute(expresion, ""));
            return resultado.ToString("X"); // Convertir resultado a hexadecimal
        }

        public string DeterminarTipoExpresion(string expresion)
        {
            List<string> tokens = TokenizarTipo(expresion);
            int términosRelativos = 0;
            int términosAbsolutos = 0;
            int balanceRelativos = 0; // Para verificar parejas con signos opuestos
            int bloqueTermino;
            bool tieneError = false;

            for (int i = 0; i < tokens.Count; i++)
            {
                string token = tokens[i];

                if (EsOperadorTipo(token) || token == "(" || token == ")")
                {
                    continue; // Ignorar operadores y paréntesis
                }

                int signo = ObtenerSigno(tokens, i);
                if (EsConstanteTipo(token, out _))
                {
                    términosAbsolutos++;
                }
                else if (EsSimboloTipo(token, out _, out string tipo, out string bloque))
                {
                    bloqueTermino = Convert.ToInt32(bloque);
                    if (bloqueTermino == bloqueactual)
                    {
                        if (tipo == "R")
                        {
                            términosRelativos++;
                            balanceRelativos += signo; // Se suman positivos y negativos
                        }
                        else
                        {
                            términosAbsolutos++;
                        }
                    }
                    else
                    {
                        tieneError = true;
                    }
                }
                else
                {
                    tieneError = true; // Símbolo no definido
                }
            }

            if (tieneError)
                return "Error";

            if (términosRelativos == 0)
                return "A"; // Solo términos absolutos

            if (balanceRelativos == 0)
                return "A"; // Los relativos están en parejas de signos opuestos

            if (balanceRelativos == 1)
                return "R"; // Solo un término relativo no pareado con signo positivo

            return "Error"; // No cumple ninguna regla
        }

        private int ObtenerSigno(List<string> tokens, int index)
        {
            if (index == 0) return 1; // Si es el primer término, se asume positivo
            if (tokens[index - 1] == "-") return -1;
            return 1; // Si el operador previo no es "-", el término es positivo
        }

        private bool EsOperadorTipo(string token)
        {
            return token == "+" || token == "-" || token == "*" || token == "/";
        }

        private bool EsConstanteTipo(string token, out int valor)
        {
            if (token.EndsWith("H"))
            {
                token = token.TrimEnd('H');
            }
            return int.TryParse(token, out valor) ||
                   (token.StartsWith("0x") && int.TryParse(token.Substring(2), System.Globalization.NumberStyles.HexNumber, null, out valor));
        }

        private bool EsSimboloTipo(string token, out int valor, out string tipo, out string bloque)
        {
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.Cells["DIRECCION"].Value?.ToString() == token)
                {
                    valor = Convert.ToInt32(row.Cells["DIRECCION_TAMBSIM"].Value.ToString(), 16);
                    tipo = row.Cells["TIPO"].Value?.ToString().ToUpper();
                    bloque = tipo = row.Cells["NUMBLOQUE"].Value?.ToString();
                    return true;
                }
            }
            valor = 0;
            tipo = null;
            bloque = null;
            return false;
        }

        private List<string> TokenizarTipo(string expresion)
        {
            return new List<string>(Regex.Split(expresion, @"([\+\-\*/\(\)])").Where(t => !string.IsNullOrWhiteSpace(t)));
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            // Crear una instancia de OpenFileDialog
            OpenFileDialog openFileDialog = new OpenFileDialog();

            // Configurar propiedades del cuadro de diálogo
            openFileDialog.Filter = "Archivos de texto (*.txt)|*.txt"; // Solo muestra archivos .txt
            openFileDialog.Title = "Seleccione un archivo de texto";

            // Verificar si el usuario selecciona un archivo
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Obtener la ruta del archivo seleccionado
                string filePath = openFileDialog.FileName;
                diropen = filePath;
                // Llamar a la función para leer el archivo con la ruta seleccionada
                fileopen = ReadFile(filePath);
            }
            int band = cargadatosdatagridwview(fileopen);
        }
        private int cargadatosdatagridwview(string datos)
        {
            // Dividir el texto en líneas
            string[] lineas = datos.Split(new[] { "\r\n" }, StringSplitOptions.None);

            // Inicializar contador
            int contador = 1;

            // Lista de instrucciones conocidas
            string[] instruccionesConocidas = CODOD;

            // Procesar cada línea
            foreach (var linea in lineas)
            {
                if (string.IsNullOrWhiteSpace(linea)) continue; // Saltar líneas vacías

                // Variables para almacenar datos de cada columna
                string etiqueta = "";
                string instruccion = "";
                string operando = "";

                // Dividir la línea en palabras
                string[] partes = linea.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                if (partes.Length == 3)
                {
                    // La línea tiene 3 partes: ETIQUETA, INSTRUCCIÓN, OPERANDO
                    etiqueta = partes[0];
                    instruccion = partes[1];
                    operando = partes[2];
                }
                else if (partes.Length == 2)
                {
                    // La línea tiene 2 partes
                    if (instruccionesConocidas.Contains(partes[0]))
                    {
                        // Si la primera parte es una instrucción, la segunda es el operando
                        instruccion = partes[0];
                        operando = partes[1];
                    }
                    else
                    {
                        // Si la primera parte no es una instrucción, es una etiqueta y la segunda es la instrucción
                        etiqueta = partes[0];
                        instruccion = partes[1];
                    }
                }
                else if (partes.Length == 1)
                {
                    // La línea tiene solo 1 parte, que es la instrucción
                    instruccion = partes[0];
                }

                // Agregar fila al DataGridView
                dataGridView1.Rows.Add(contador.ToString(), "", "", etiqueta, instruccion, operando, "");

                // Incrementar el contador
                contador++;
            }

            return 1; // Devolver un valor que indique éxito
        }
        static string ReadFile(string filePath)
        {
            try
            {
                return File.ReadAllText(filePath); // Lee todo el contenido del archivo y lo retorna como string
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error al leer el archivo: {e.Message}");
                return string.Empty; // Devuelve un string vacío en caso de error
            }
        }

        private void GuardarDataGridView1EnArchivo(string rutaArchivo)
        {
            // Abrir el archivo en modo escritura
            using (StreamWriter escritor = new StreamWriter(rutaArchivo))
            {
                // Recorrer las filas del DataGridView1
                foreach (DataGridViewRow fila in dataGridView1.Rows)
                {
                    if (!fila.IsNewRow) // Ignorar la fila nueva (vacía)
                    {
                        // Obtener valores de cada columna
                        string contador = fila.Cells["contador"].Value?.ToString() ?? "";
                        string cp = fila.Cells["CP"].Value?.ToString() ?? "";
                        string formato = fila.Cells["FORMATO"].Value?.ToString() ?? "";
                        string etiqueta = fila.Cells["ETIQUETA"].Value?.ToString() ?? "";
                        string instruccion = fila.Cells["INSTRUCCION"].Value?.ToString() ?? "";
                        string operando = fila.Cells["OPERANDO"].Value?.ToString() ?? "";
                        string modoOError = fila.Cells["MODO_O_ERROR"].Value?.ToString() ?? "";
                        string codob = fila.Cells["CODOB"].Value?.ToString() ?? "";
                        string errcodob = fila.Cells["ERRORESCODOB"].Value?.ToString() ?? "";

                        // Escribir en el archivo cada columna, separada por comas (o usar otro delimitador si prefieres)
                        escritor.WriteLine($"{contador},{cp},{formato},{etiqueta},{instruccion},{operando},{modoOError},{codob},{errcodob}");
                    }
                }
            }
        }
        private void GuardarDataGridView2EnArchivo(string rutaArchivo)
        {
            // Abrir el archivo en modo escritura
            using (StreamWriter escritor = new StreamWriter(rutaArchivo))
            {
                // Recorrer las filas del DataGridView2
                foreach (DataGridViewRow fila in dataGridView2.Rows)
                {
                    if (!fila.IsNewRow) // Ignorar la fila nueva (vacía)
                    {
                        // Obtener valores de cada columna
                        string direccion = fila.Cells["DIRECCION"].Value?.ToString() ?? "";
                        string direccionTamsim = fila.Cells["DIRECCION_TAMBSIM"].Value?.ToString() ?? "";

                        // Escribir en el archivo cada columna, separada por comas (o usar otro delimitador si prefieres)
                        escritor.WriteLine($"{direccion},{direccionTamsim}");
                    }
                }
            }
        }

        private void GuardarDataGridView3EnArchivo(string rutaArchivo)
        {
            // Abrir el archivo en modo escritura
            using (StreamWriter escritor = new StreamWriter(rutaArchivo))
            {
                // Recorrer las filas del DataGridView2
                foreach (DataGridViewRow fila in dataGridView3.Rows)
                {
                    if (!fila.IsNewRow) // Ignorar la fila nueva (vacía)
                    {
                        // Obtener valores de cada columna
                        string numbloq = fila.Cells["NUMEROBLOQUE"].Value?.ToString() ?? "";
                        string namebloq = fila.Cells["NAMEBLOQUE"].Value?.ToString() ?? "";
                        string sizebloq = fila.Cells["SIZEBLOQUE"].Value?.ToString() ?? "";
                        string dirinicio = fila.Cells["DIRINICIO"].Value?.ToString() ?? "";

                        // Escribir en el archivo cada columna, separada por comas (o usar otro delimitador si prefieres)
                        escritor.WriteLine($"{numbloq},{namebloq},{sizebloq},{dirinicio}");
                    }
                }
            }
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            VALORCP.Text = "Tamaño del programa";
            dataGridView1.Rows.Clear();
            dataGridView2.Rows.Clear();
            dataGridView3.Rows.Clear();
            richTextBox2.Clear();
            dataGridView5.Rows.Clear();
            control = 0;
            Array.Clear(etiquetatamsim, 0, etiquetatamsim.Length);
        }

        private void análisisSintácticoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Limpiar resultados anteriores
            richTextBox1.Clear();

            // Verificar que haya datos en el DataGridView
            if (dataGridView1.Rows.Count == 0)
            {
                richTextBox1.Text = "Error: No hay datos para analizar.";
                return;
            }
            // Validar primera línea (debe ser START)
            string primeraInstruccion = dataGridView1.Rows[0].Cells["INSTRUCCION"].Value?.ToString();
            if (primeraInstruccion != "START")
            {
                richTextBox1.Text = "Se encontró un error en la línea 1. La primera instrucción debe ser START.";
                return;
            }

            // Validar última línea (debe ser END)
            string ultimaInstruccion = dataGridView1.Rows[dataGridView1.Rows.Count - 2].Cells["INSTRUCCION"].Value?.ToString();
            if (ultimaInstruccion != "END")
            {
                int numLinea = Convert.ToInt32(dataGridView1.Rows[dataGridView1.Rows.Count - 2].Cells["contador"].Value);
                richTextBox1.Text = $"Se encontró un error en la línea {numLinea}. La última instrucción debe ser END.";
                return;
            }

            // Validar todas las instrucciones
            bool errorEncontrado = false;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // Saltar filas vacías
                if (row.IsNewRow) continue;

                string instruccion = row.Cells["INSTRUCCION"].Value?.ToString();
                int numLinea = Convert.ToInt32(row.Cells["contador"].Value);

                // Verificar si la instrucción está en el arreglo CODOD o es START/END (que ya validamos)
                if (instruccion != "START" && instruccion != "END" && !CODOD.Contains(instruccion))
                {
                    richTextBox1.AppendText($"Se encontró un error en la línea {numLinea}. Instrucción no válida: {instruccion}\n");
                    errorEncontrado = true;
                }
            }

            if (!errorEncontrado)
            {
                richTextBox1.Text = "Análisis sintáctico completado sin errores.";
            }
        }

        private void erPasoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string CP_counter = "000000"; // Inicializamos CP_counter como string en hexadecimal
            cpnum = 0; // Inicializamos el valor numérico del CP

            if (dataGridView1.Rows.Count > 0)
            {
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    DataGridViewRow fila = dataGridView1.Rows[i];

                    // Convertimos cpnum a hexadecimal y lo asignamos a CP_counter
                    CP_counter = cpnum.ToString("X6");
                    fila.Cells["CP"].Value = CP_counter; // Asignamos el CP en la columna CP

                    // Obtenemos los valores de Etiqueta, Instrucción y Operando
                    string etiqueta = fila.Cells["ETIQUETA"].Value?.ToString();
                    string instruccion = fila.Cells["INSTRUCCION"].Value?.ToString();
                    string operando = fila.Cells["OPERANDO"].Value?.ToString();

                    // Verificación de etiqueta
                    // Verificación de etiqueta
                    if (!string.IsNullOrEmpty(etiqueta))
                    {
                        // Verificar si la instrucción es "START" y no agregar la primera etiqueta
                        if (instruccion == "START")
                        {
                            // No agregar la etiqueta en dataGridView2 ni a etiquetatamsim
                            int rowIndex = dataGridView3.Rows.Add();
                            dataGridView3.Rows[rowIndex].Cells["NUMEROBLOQUE"].Value = "0";
                            dataGridView3.Rows[rowIndex].Cells["NAMEBLOQUE"].Value = "Por omision";
                            dataGridView3.Rows[rowIndex].Cells["DIRINICIO"].Value = "000000";
                            dataGridView3.Rows[rowIndex].Cells["SIZEBLOQUE"].Value = CP_counter;
                            dataGridView3.Rows[rowIndex].Cells["CONTROLBLOQUE"].Value = control;
                            bloqueactual = 0;
                            fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                            fila.Cells["MODO_O_ERROR"].Value = codetext1;
                            fila.Cells["FORMATO"].Value = codetext1;
                            fila.Cells["SECCION"].Value = control;
                            dataGridView5.Rows.Add(etiqueta, "000000", control);
                        }
                    }

                    // Procesamiento de instrucción
                    if (!string.IsNullOrEmpty(instruccion))
                    {
                        if (instruccion == "START" || instruccion == "END" || instruccion == "BASE")
                        {
                            // No incrementar CP para estas instrucciones
                            fila.Cells["FORMATO"].Value = codetext1;
                            fila.Cells["MODO_O_ERROR"].Value = codetext1;
                            fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                            fila.Cells["SECCION"].Value = control;

                            // No se incrementa el CP para estas instrucciones
                            incrementocp = 0;
                            if (!etiqueta.Equals("") && instruccion == "BASE")
                            {
                                bool etiquetaExisteEnMismaSeccion = false;

                                // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                foreach (DataGridViewRow row in dataGridView2.Rows)
                                {
                                    if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                    {
                                        if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                        {
                                            etiquetaExisteEnMismaSeccion = true;
                                        }
                                        break;
                                    }
                                }

                                if (!etiquetaExisteEnMismaSeccion)
                                {
                                    // Si no existe en la misma sección, podemos agregarla
                                    Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                    etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                    dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                }
                                else
                                {
                                    // Si ya existe en la misma sección, marcamos error
                                    fila.Cells["MODO_O_ERROR"].Value = error2;
                                }
                            }

                            if (instruccion == "END")
                            {
                                if (dataGridView3.Rows.Count > 0)
                                {
                                    DataGridViewRow primeraFila = dataGridView3.Rows[0];
                                    primeraFila.Cells["SIZEBLOQUE"].Value = CP_counter;
                                }

                                // Buscar el primer CSECT anterior al END
                                string cpAnteriorACSECT = "000000"; // Valor por defecto
                                int incrementoEND = 0;
                                bool encontradoCSECT = false;

                                // Recorrer hacia atrás desde la fila actual (END) hasta el inicio
                                for (int j = i - 1; j >= 0; j--)
                                {
                                    DataGridViewRow filaAnterior = dataGridView1.Rows[j];
                                    string instruccionAnterior = filaAnterior.Cells["INSTRUCCION"].Value?.ToString();

                                    if (instruccionAnterior == "CSECT")
                                    {
                                        encontradoCSECT = true;
                                        // Tomar la fila anterior al CSECT (si existe)
                                        if (j > 0)
                                        {
                                            DataGridViewRow filaPreCSECT = dataGridView1.Rows[j - 1];
                                            cpAnteriorACSECT = filaPreCSECT.Cells["CP"].Value?.ToString() ?? "000000";

                                            // Determinar incremento basado en el formato de la fila anterior al CSECT
                                            string formatoPreCSECT = filaPreCSECT.Cells["FORMATO"].Value?.ToString();

                                            if (formatoPreCSECT == formato1) incrementoEND = 1;
                                            else if (formatoPreCSECT == formato2) incrementoEND = 2;
                                            else if (formatoPreCSECT == formato3) incrementoEND = 3;
                                            else if (formatoPreCSECT == formato4) incrementoEND = 4;
                                            else if (filaPreCSECT.Cells["INSTRUCCION"].Value?.ToString() == "RESW")
                                            {
                                                if (filaPreCSECT.Cells["OPERANDO"].Value.ToString().EndsWith("H"))
                                                {
                                                    // Operando hexadecimal
                                                    string hexValue = filaPreCSECT.Cells["OPERANDO"].Value.ToString().TrimEnd('H');
                                                    if (int.TryParse(hexValue, System.Globalization.NumberStyles.HexNumber, null, out int reswValue))
                                                    {
                                                        incrementoEND = reswValue * 3;

                                                    }
                                                }
                                                else
                                                {
                                                    // Operando decimal
                                                    if (int.TryParse(filaPreCSECT.Cells["OPERANDO"].Value.ToString(), out int decimalValue))
                                                    {
                                                        incrementoEND = decimalValue * 3;

                                                    }
                                                }
                                            }
                                            else if (formatoPreCSECT == codetext1) incrementoEND = 0;
                                        }
                                        break;
                                    }
                                }

                                // Si no se encontró CSECT, tomar el último CP antes del END y su formato
                                if (!encontradoCSECT)
                                {
                                    for (int j = i - 1; j >= 0; j--)
                                    {
                                        DataGridViewRow filaAnterior = dataGridView1.Rows[j];
                                        if (!string.IsNullOrEmpty(filaAnterior.Cells["CP"].Value?.ToString()))
                                        {
                                            cpAnteriorACSECT = filaAnterior.Cells["CP"].Value.ToString();

                                            // Determinar incremento basado en el formato de esta fila
                                            string formatoPreEND = filaAnterior.Cells["FORMATO"].Value?.ToString();

                                            if (formatoPreEND == formato1) incrementoEND = 1;
                                            else if (formatoPreEND == formato2) incrementoEND = 2;
                                            else if (formatoPreEND == formato3) incrementoEND = 3;
                                            else if (formatoPreEND == formato4) incrementoEND = 4;
                                            else if (formatoPreEND == codetext1) incrementoEND = 0;
                                            break;
                                        }
                                    }
                                }

                                // Convertir cpAnteriorACSECT a número, sumar el incremento y formatear
                                if (int.TryParse(cpAnteriorACSECT, NumberStyles.HexNumber, null, out int cpNum))
                                {
                                    cpNum += incrementoEND;
                                    CP_counter = cpNum.ToString("X6");
                                    fila.Cells["CP"].Value = CP_counter;
                                }
                                else
                                {
                                    fila.Cells["CP"].Value = cpAnteriorACSECT; // Si no se puede parsear, mantener el valor original
                                }

                                fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                fila.Cells["SECCION"].Value = "0";
                                // Detenemos el procesamiento al encontrar "END"
                                break;
                            }
                        }
                        else if (instruccion == "ORG")
                        {
                            // Procesar directiva ORG
                            if (operando.EndsWith("H"))
                            {
                                string hexValue = operando.TrimEnd('H');

                                if (int.TryParse(hexValue, NumberStyles.HexNumber, null, out int nuevoCP))
                                {
                                    cpnum = nuevoCP;
                                    CP_counter = cpnum.ToString("X6");
                                    fila.Cells["CP"].Value = CP_counter;
                                    fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                    incrementocp = 0;
                                    fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                    fila.Cells["SECCION"].Value = control;
                                }
                                else
                                {
                                    fila.Cells["MODO_O_ERROR"].Value = error1;
                                }
                            }
                            else if (!string.IsNullOrEmpty(operando))
                            {
                                Console.WriteLine($"Intentando convertir decimal: '{operando}'");

                                if (int.TryParse(operando, out int nuevoCP))
                                {
                                    cpnum = nuevoCP;
                                    CP_counter = cpnum.ToString("X6");
                                    fila.Cells["CP"].Value = CP_counter;
                                    fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                    incrementocp = 0;
                                    fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                    fila.Cells["SECCION"].Value = control;
                                }
                                else
                                {
                                    fila.Cells["MODO_O_ERROR"].Value = error1;
                                }
                            }
                        }
                        else if (instruccionesformat1.Contains(instruccion))
                        {
                            fila.Cells["FORMATO"].Value = formato1;
                            if (operando == "")
                            {
                                incrementocp = 1; // Ajuste según el formato
                                fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                fila.Cells["SECCION"].Value = control;
                                if (!etiqueta.Equals(""))
                                {
                                    bool etiquetaExisteEnMismaSeccion = false;

                                    // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                    foreach (DataGridViewRow row in dataGridView2.Rows)
                                    {
                                        if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                        {
                                            if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                            {
                                                etiquetaExisteEnMismaSeccion = true;
                                            }
                                            break;
                                        }
                                    }

                                    if (!etiquetaExisteEnMismaSeccion)
                                    {
                                        // Si no existe en la misma sección, podemos agregarla
                                        Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                        etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                        dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                    }
                                    else
                                    {
                                        // Si ya existe en la misma sección, marcamos error
                                        fila.Cells["MODO_O_ERROR"].Value = error2;
                                    }
                                }
                            }
                            else
                            {
                                incrementocp = 0;
                                fila.Cells["MODO_O_ERROR"].Value = error1;
                            }
                        }//formato1
                        else if (instruccionesformat2.Contains(instruccion))
                        {
                            // Verificar si la instrucción contiene 1 o 2 banderas
                            int contadorBanderas = 0;
                            foreach (string bandera in banderas)
                            {
                                if (instruccion.Contains(bandera))
                                {
                                    contadorBanderas++;
                                }
                            }

                            // Si contiene al menos 1 o hasta 2 banderas
                            if (contadorBanderas > 0 && contadorBanderas <= 2)
                            {
                                fila.Cells["FORMATO"].Value = formato2;
                                incrementocp = 2;
                                fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                fila.Cells["SECCION"].Value = control;
                                if (!etiqueta.Equals(""))
                                {
                                    bool etiquetaExisteEnMismaSeccion = false;

                                    // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                    foreach (DataGridViewRow row in dataGridView2.Rows)
                                    {
                                        if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                        {
                                            if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                            {
                                                etiquetaExisteEnMismaSeccion = true;
                                            }
                                            break;
                                        }
                                    }

                                    if (!etiquetaExisteEnMismaSeccion)
                                    {
                                        // Si no existe en la misma sección, podemos agregarla
                                        Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                        etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                        dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                    }
                                    else
                                    {
                                        // Si ya existe en la misma sección, marcamos error
                                        fila.Cells["MODO_O_ERROR"].Value = error2;
                                    }
                                }
                            }
                            else
                            {
                                incrementocp = 0; // Si no cumple la condición, incrementar CP en 0
                                fila.Cells["MODO_O_ERROR"].Value = error1;
                            }
                        }//formato2
                        else if (instruccionesformat3.Contains(instruccion))
                        {
                            fila.Cells["FORMATO"].Value = formato3;
                            incrementocp = 3;
                            if (fila.Cells["OPERANDO"].Value.ToString().Contains(inmediato))
                            {
                                fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                fila.Cells["MODO_O_ERROR"].Value = codetext4;
                                fila.Cells["SECCION"].Value = control;
                            }
                            else if (fila.Cells["OPERANDO"].Value.ToString().Contains(indirecto))
                            {
                                fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                fila.Cells["MODO_O_ERROR"].Value = codetext3;
                                fila.Cells["SECCION"].Value = control;
                            }
                            else
                            {
                                fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                fila.Cells["MODO_O_ERROR"].Value = codetext2;
                                fila.Cells["SECCION"].Value = control;
                            }
                            if (!etiqueta.Equals(""))
                            {
                                bool etiquetaExisteEnMismaSeccion = false;

                                // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                foreach (DataGridViewRow row in dataGridView2.Rows)
                                {
                                    if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                    {
                                        if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                        {
                                            etiquetaExisteEnMismaSeccion = true;
                                        }
                                        break;
                                    }
                                }

                                if (!etiquetaExisteEnMismaSeccion)
                                {
                                    // Si no existe en la misma sección, podemos agregarla
                                    Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                    etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                    dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                }
                                else
                                {
                                    // Si ya existe en la misma sección, marcamos error
                                    fila.Cells["MODO_O_ERROR"].Value = error2;
                                }
                            }
                        }//formato3
                        else if (instruccionesformat4.Contains(instruccion))
                        {
                            fila.Cells["FORMATO"].Value = formato4;
                            incrementocp = 4;
                            if (fila.Cells["OPERANDO"].Value.ToString().Contains(inmediato))
                            {
                                fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                fila.Cells["MODO_O_ERROR"].Value = codetext4;
                                fila.Cells["SECCION"].Value = control;
                            }
                            else if (fila.Cells["OPERANDO"].Value.ToString().Contains(indirecto))
                            {
                                fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                fila.Cells["MODO_O_ERROR"].Value = codetext3;
                                fila.Cells["SECCION"].Value = control;
                            }
                            else
                            {
                                fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                fila.Cells["MODO_O_ERROR"].Value = codetext2;
                                fila.Cells["SECCION"].Value = control;
                            }
                            if (!etiqueta.Equals(""))
                            {
                                bool etiquetaExisteEnMismaSeccion = false;

                                // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                foreach (DataGridViewRow row in dataGridView2.Rows)
                                {
                                    if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                    {
                                        if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                        {
                                            etiquetaExisteEnMismaSeccion = true;
                                        }
                                        break;
                                    }
                                }

                                if (!etiquetaExisteEnMismaSeccion)
                                {
                                    // Si no existe en la misma sección, podemos agregarla
                                    Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                    etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                    dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                }
                                else
                                {
                                    // Si ya existe en la misma sección, marcamos error
                                    fila.Cells["MODO_O_ERROR"].Value = error2;
                                }
                            }
                        }//formato4
                        else if (instruccion == "RESW")
                        {
                            if (!string.IsNullOrEmpty(operando))
                            {
                                if (operando.EndsWith("H"))
                                {
                                    // Operando hexadecimal
                                    string hexValue = operando.TrimEnd('H');
                                    if (int.TryParse(hexValue, System.Globalization.NumberStyles.HexNumber, null, out int reswValue))
                                    {
                                        incrementocp = reswValue * 3;
                                        fila.Cells["FORMATO"].Value = codetext1;
                                        fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                        fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                        fila.Cells["SECCION"].Value = control;
                                        if (!etiqueta.Equals(""))
                                        {
                                            bool etiquetaExisteEnMismaSeccion = false;

                                            // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                            foreach (DataGridViewRow row in dataGridView2.Rows)
                                            {
                                                if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                                {
                                                    if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                                    {
                                                        etiquetaExisteEnMismaSeccion = true;
                                                    }
                                                    break;
                                                }
                                            }

                                            if (!etiquetaExisteEnMismaSeccion)
                                            {
                                                // Si no existe en la misma sección, podemos agregarla
                                                Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                                etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                                dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                            }
                                            else
                                            {
                                                // Si ya existe en la misma sección, marcamos error
                                                fila.Cells["MODO_O_ERROR"].Value = error2;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        fila.Cells["MODO_O_ERROR"].Value = error1;
                                        fila.Cells["FORMATO"].Value = codetext1;
                                        incrementocp = 0;
                                    }
                                }
                                else
                                {
                                    // Operando decimal
                                    if (int.TryParse(operando, out int decimalValue))
                                    {
                                        incrementocp = decimalValue * 3;
                                        fila.Cells["FORMATO"].Value = codetext1;
                                        fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                        fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                        fila.Cells["SECCION"].Value = control;
                                        if (!etiqueta.Equals(""))
                                        {
                                            bool etiquetaExisteEnMismaSeccion = false;

                                            // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                            foreach (DataGridViewRow row in dataGridView2.Rows)
                                            {
                                                if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                                {
                                                    if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                                    {
                                                        etiquetaExisteEnMismaSeccion = true;
                                                    }
                                                    break;
                                                }
                                            }

                                            if (!etiquetaExisteEnMismaSeccion)
                                            {
                                                // Si no existe en la misma sección, podemos agregarla
                                                Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                                etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                                dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                            }
                                            else
                                            {
                                                // Si ya existe en la misma sección, marcamos error
                                                fila.Cells["MODO_O_ERROR"].Value = error2;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        fila.Cells["MODO_O_ERROR"].Value = error1;
                                        fila.Cells["FORMATO"].Value = codetext1;
                                        incrementocp = 0;
                                    }
                                }
                            }
                            else
                            {
                                fila.Cells["MODO_O_ERROR"].Value = error1;
                                fila.Cells["FORMATO"].Value = codetext1;
                                incrementocp = 0;
                            }
                        }

                        else if (instruccion == "RESB")
                        {
                            if (!string.IsNullOrEmpty(operando))
                            {
                                if (operando.EndsWith("H"))
                                {
                                    // Operando hexadecimal
                                    string hexValue = operando.TrimEnd('H');
                                    if (int.TryParse(hexValue, System.Globalization.NumberStyles.HexNumber, null, out int resbValue))
                                    {
                                        incrementocp = resbValue;
                                        fila.Cells["FORMATO"].Value = codetext1;
                                        fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                        fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                        fila.Cells["SECCION"].Value = control;
                                        if (!etiqueta.Equals(""))
                                        {
                                            bool etiquetaExisteEnMismaSeccion = false;

                                            // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                            foreach (DataGridViewRow row in dataGridView2.Rows)
                                            {
                                                if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                                {
                                                    if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                                    {
                                                        etiquetaExisteEnMismaSeccion = true;
                                                    }
                                                    break;
                                                }
                                            }

                                            if (!etiquetaExisteEnMismaSeccion)
                                            {
                                                // Si no existe en la misma sección, podemos agregarla
                                                Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                                etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                                dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                            }
                                            else
                                            {
                                                // Si ya existe en la misma sección, marcamos error
                                                fila.Cells["MODO_O_ERROR"].Value = error2;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        fila.Cells["MODO_O_ERROR"].Value = error1;
                                        incrementocp = 0;
                                        fila.Cells["FORMATO"].Value = codetext1;
                                    }
                                }
                                else
                                {
                                    // Operando decimal
                                    if (int.TryParse(operando, out int decimalValue))
                                    {
                                        incrementocp = decimalValue;
                                        fila.Cells["FORMATO"].Value = codetext1;
                                        fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                        fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                        fila.Cells["SECCION"].Value = control;
                                        if (!etiqueta.Equals(""))
                                        {
                                            bool etiquetaExisteEnMismaSeccion = false;

                                            // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                            foreach (DataGridViewRow row in dataGridView2.Rows)
                                            {
                                                if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                                {
                                                    if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                                    {
                                                        etiquetaExisteEnMismaSeccion = true;
                                                    }
                                                    break;
                                                }
                                            }

                                            if (!etiquetaExisteEnMismaSeccion)
                                            {
                                                // Si no existe en la misma sección, podemos agregarla
                                                Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                                etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                                dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                            }
                                            else
                                            {
                                                // Si ya existe en la misma sección, marcamos error
                                                fila.Cells["MODO_O_ERROR"].Value = error2;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        fila.Cells["MODO_O_ERROR"].Value = error1;
                                        incrementocp = 0;
                                        fila.Cells["FORMATO"].Value = codetext1;
                                    }
                                }
                            }
                            else
                            {
                                fila.Cells["MODO_O_ERROR"].Value = error1;
                                incrementocp = 0;
                                fila.Cells["FORMATO"].Value = codetext1;
                            }
                        }
                        else if (instruccion == "WORD")
                        {
                            // La instrucción WORD suma 3 al CP
                            incrementocp = 3;
                            fila.Cells["FORMATO"].Value = codetext1;
                            fila.Cells["MODO_O_ERROR"].Value = codetext1;
                            fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                            fila.Cells["SECCION"].Value = control;
                            if (!etiqueta.Equals(""))
                            {
                                bool etiquetaExisteEnMismaSeccion = false;

                                // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                foreach (DataGridViewRow row in dataGridView2.Rows)
                                {
                                    if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                    {
                                        if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                        {
                                            etiquetaExisteEnMismaSeccion = true;
                                        }
                                        break;
                                    }
                                }

                                if (!etiquetaExisteEnMismaSeccion)
                                {
                                    // Si no existe en la misma sección, podemos agregarla
                                    Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                    etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                    dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                }
                                else
                                {
                                    // Si ya existe en la misma sección, marcamos error
                                    fila.Cells["MODO_O_ERROR"].Value = error2;
                                }
                            }
                        }
                        else if (instruccion == "BYTE")
                        {
                            if (!string.IsNullOrEmpty(operando))
                            {
                                if (operando.StartsWith("C'") && operando.EndsWith("'"))
                                {
                                    // Formato de caracteres C'caracteres'
                                    string caracteres = operando.Substring(2, operando.Length - 3);
                                    incrementocp = caracteres.Length;
                                    fila.Cells["FORMATO"].Value = codetext1;
                                    fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                    fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                    fila.Cells["SECCION"].Value = control;
                                    if (!etiqueta.Equals(""))
                                    {
                                        bool etiquetaExisteEnMismaSeccion = false;

                                        // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                        foreach (DataGridViewRow row in dataGridView2.Rows)
                                        {
                                            if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                            {
                                                if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                                {
                                                    etiquetaExisteEnMismaSeccion = true;
                                                }
                                                break;
                                            }
                                        }

                                        if (!etiquetaExisteEnMismaSeccion)
                                        {
                                            // Si no existe en la misma sección, podemos agregarla
                                            Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                            etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                            dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                        }
                                        else
                                        {
                                            // Si ya existe en la misma sección, marcamos error
                                            fila.Cells["MODO_O_ERROR"].Value = error2;
                                        }
                                    }
                                }
                                else if (operando.StartsWith("X'") && operando.EndsWith("'"))
                                {
                                    // Formato hexadecimal X'AFDE012'
                                    string hexValue = operando.Substring(2, operando.Length - 3);
                                    int length = hexValue.Length;

                                    // Ajustamos la longitud a par
                                    if (length % 2 != 0)
                                    {
                                        length++;
                                    }
                                    incrementocp = length / 2;
                                    fila.Cells["FORMATO"].Value = codetext1;
                                    fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                    fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                    fila.Cells["SECCION"].Value = control;
                                    if (!etiqueta.Equals(""))
                                    {
                                        bool etiquetaExisteEnMismaSeccion = false;

                                        // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                        foreach (DataGridViewRow row in dataGridView2.Rows)
                                        {
                                            if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                            {
                                                if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                                {
                                                    etiquetaExisteEnMismaSeccion = true;
                                                }
                                                break;
                                            }
                                        }

                                        if (!etiquetaExisteEnMismaSeccion)
                                        {
                                            // Si no existe en la misma sección, podemos agregarla
                                            Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                            etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                            dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                        }
                                        else
                                        {
                                            // Si ya existe en la misma sección, marcamos error
                                            fila.Cells["MODO_O_ERROR"].Value = error2;
                                        }
                                    }
                                }
                                else
                                {
                                    // Error en formato de BYTE
                                    fila.Cells["MODO_O_ERROR"].Value = error1;
                                    incrementocp = 0;
                                }
                            }
                            else
                            {
                                fila.Cells["MODO_O_ERROR"].Value = error1;
                                incrementocp = 0;
                            }
                        }
                        else
                        {
                            // Si no se reconoce la instrucción, se asigna codetext1 a FORMATO
                            fila.Cells["FORMATO"].Value = codetext1;
                            fila.Cells["MODO_O_ERROR"].Value = error3;
                            incrementocp = 0;
                        }
                        if (instruccion == "EQU")
                        {
                            // Si el operando es un asterisco, asignar el valor del CP actual
                            if (operando == "*")
                            {
                                // Insertar la etiqueta en TABSIM con el valor del CP actual
                                dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                fila.Cells["FORMATO"].Value = codetext1;
                                fila.Cells["SECCION"].Value = control;
                                incrementocp = 0;
                            }
                            else
                            {
                                string valorEQU = EvaluarEQU(operando);
                                string tipo = "";
                                string resultado = "";
                                if (valorEQU == "Error")
                                {
                                    tipo = "A";
                                    resultado = "FFFFFF";
                                    fila.Cells["MODO_O_ERROR"].Value = "Error: expresión invalida";
                                    fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                }
                                else
                                {
                                    tipo = DeterminarTipoExpresion(operando);
                                    if (tipo == "Error")
                                    {
                                        tipo = "A";
                                        resultado = "FFFFFF";
                                        fila.Cells["MODO_O_ERROR"].Value = "Error: expresión invalida";
                                        fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                    }
                                    else
                                    {
                                        resultado = valorEQU.PadLeft(6, '0');
                                        fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                        fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                    }
                                }

                                // Agregamos el símbolo en TABSIM con el valor de EQU y su tipo
                                dataGridView2.Rows.Add(etiqueta, resultado, tipo, bloqueactual.ToString(), "No", control);

                                // No se incrementa el CP para EQU
                                fila.Cells["FORMATO"].Value = codetext1;
                                fila.Cells["SECCION"].Value = control;
                                incrementocp = 0;
                            }
                        }
                        if (instruccion == "USE")
                        {
                            string nombreBloque = string.IsNullOrEmpty(operando) ? "Por omision" : operando;
                            string numeroBloqueExistente = ObtenerNumeroBloque(nombreBloque);

                            if (numeroBloqueExistente == null)
                            {
                                // NUEVO BLOQUE
                                bloqueactual = ObtenerSiguienteNumeroBloque();
                                int rowIndex = dataGridView3.Rows.Add();
                                dataGridView3.Rows[rowIndex].Cells["NUMEROBLOQUE"].Value = bloqueactual.ToString();
                                dataGridView3.Rows[rowIndex].Cells["NAMEBLOQUE"].Value = nombreBloque;
                                dataGridView3.Rows[rowIndex].Cells["DIRINICIO"].Value = "000000";
                                dataGridView3.Rows[rowIndex].Cells["SIZEBLOQUE"].Value = CP_counter;
                                dataGridView3.Rows[rowIndex].Cells["CONTROLBLOQUE"].Value = control;
                                cpnum = 0;
                            }
                            else
                            {
                                // BLOQUE EXISTENTE
                                bloqueactual = int.Parse(numeroBloqueExistente);
                                var (ultimoCP, ultimoIncremento) = ObtenerUltimoCPYIncrementoDelBloque(nombreBloque);
                                cpnum = string.IsNullOrEmpty(ultimoCP) ? 0 : Convert.ToInt32(ultimoCP, 16);
                                cpnum += ultimoIncremento;
                            }

                            CP_counter = cpnum.ToString("X6");
                            fila.Cells["CP"].Value = CP_counter;
                            fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                            fila.Cells["MODO_O_ERROR"].Value = codetext1;
                            fila.Cells["SECCION"].Value = control;
                            incrementocp = 0;
                        }
                        if (instruccion == "CSECT")
                        {
                            incrementocp = 0;

                            // Actualizar bloques
                            if (bloqueactual != 0)
                            {
                                actualizadireccion(bloqueactual.ToString(), CP_counter, control);
                                lastdircontrol = CP_counter;
                                bloqueactual = 0;
                                fila.Cells["CP"].Value = "000000";
                            }

                            control = control + 1;

                            // Registrar nueva sección de control
                            dataGridView5.Rows.Add(etiqueta, "000000", control);
                            actualiabloques();

                            // Reiniciar contadores
                            bloqueactual = 0;
                            CP_counter = "000000";
                            cpnum = 0;
                            int rowIndex = dataGridView3.Rows.Add();
                            dataGridView3.Rows[rowIndex].Cells["NUMEROBLOQUE"].Value = "0";
                            dataGridView3.Rows[rowIndex].Cells["NAMEBLOQUE"].Value = "Por omision";
                            dataGridView3.Rows[rowIndex].Cells["DIRINICIO"].Value = "000000";
                            dataGridView3.Rows[rowIndex].Cells["SIZEBLOQUE"].Value = CP_counter;
                            dataGridView3.Rows[rowIndex].Cells["CONTROLBLOQUE"].Value = control;

                            fila.Cells["CP"].Value = "000000";
                            fila.Cells["FORMATO"].Value = codetext1;
                            fila.Cells["MODO_O_ERROR"].Value = codetext1;
                            fila.Cells["CODOB"].Value = codetext1;
                            fila.Cells["ERRORESCODOB"].Value = codetext1;
                            fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                            fila.Cells["SECCION"].Value = control;
                        }
                        else if (instruccion == "EXTREF")
                        {
                            string data = operando;
                            data = operando.Replace(",", " ").Replace("+", " ")
                                         .Replace("-", " ").Replace("(", " ").Replace(")", " ").Replace("/", " ")
                                         .Replace("*", " ");

                            if (data != "")
                            {
                                string[] resultado = data.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                                foreach (string item in resultado)
                                {
                                    dataGridView2.Rows.Add(item, codetext1, codetext1, codetext1, "Si", control);
                                }
                            }
                            fila.Cells["FORMATO"].Value = codetext1;
                            fila.Cells["MODO_O_ERROR"].Value = codetext1;
                            fila.Cells["CODOB"].Value = codetext1;
                            fila.Cells["ERRORESCODOB"].Value = codetext1;
                            fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                            fila.Cells["SECCION"].Value = control;
                        }
                        else if (instruccion == "EXTDEF")
                        {
                            incrementocp = 0;
                            fila.Cells["FORMATO"].Value = codetext1;
                            fila.Cells["MODO_O_ERROR"].Value = codetext1;
                            fila.Cells["CODOB"].Value = codetext1;
                            fila.Cells["ERRORESCODOB"].Value = codetext1;
                            fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                            fila.Cells["SECCION"].Value = control;
                        }
                    }

                    // Convertimos cpnum a hexadecimal antes de incrementar
                    cpnum += incrementocp;
                }
            }
            CalcularTamanosBloques();
            CalcularDireccionesRelativas();

            ActualizarTamanioPrograma();
            DataGridViewRow rowEND = dataGridView1.Rows[dataGridView1.RowCount - 2];
            rowEND.Cells["BLOQUE"].Value = "0";
        }

        private void doPasoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            paso2 paso2 = new paso2(this); // Pasar el formulario completo
            paso2.Ejecutar(); // Método para realizar las tareas necesarias
        }

        private void programaObjetoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ProgramaObjeto programaObjeto = new ProgramaObjeto(this);
            programaObjeto.Ejecutar();
        }

        private void ensamblarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Limpiar resultados anteriores
            richTextBox1.Clear();

            // Verificar que haya datos en el DataGridView
            if (dataGridView1.Rows.Count == 0)
            {
                richTextBox1.Text = "Error: No hay datos para analizar.";
                return;
            }
            // Validar primera línea (debe ser START)
            string primeraInstruccion = dataGridView1.Rows[0].Cells["INSTRUCCION"].Value?.ToString();
            if (primeraInstruccion != "START")
            {
                richTextBox1.Text = "Se encontró un error en la línea 1. La primera instrucción debe ser START.";
                return;
            }

            // Validar última línea (debe ser END)
            string ultimaInstruccion = dataGridView1.Rows[dataGridView1.Rows.Count - 2].Cells["INSTRUCCION"].Value?.ToString();
            if (ultimaInstruccion != "END")
            {
                int numLinea = Convert.ToInt32(dataGridView1.Rows[dataGridView1.Rows.Count - 2].Cells["contador"].Value);
                richTextBox1.Text = $"Se encontró un error en la línea {numLinea}. La última instrucción debe ser END.";
                return;
            }

            // Validar todas las instrucciones
            bool errorEncontrado = false;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // Saltar filas vacías
                if (row.IsNewRow) continue;

                string instruccion = row.Cells["INSTRUCCION"].Value?.ToString();
                int numLinea = Convert.ToInt32(row.Cells["contador"].Value);

                // Verificar si la instrucción está en el arreglo CODOD o es START/END (que ya validamos)
                if (instruccion != "START" && instruccion != "END" && !CODOD.Contains(instruccion))
                {
                    richTextBox1.AppendText($"Se encontró un error en la línea {numLinea}. Instrucción no válida: {instruccion}\n");
                    errorEncontrado = true;
                }
            }

            if (!errorEncontrado)
            {
                richTextBox1.Text = "Análisis sintáctico completado sin errores.";
            }
            string CP_counter = "000000"; // Inicializamos CP_counter como string en hexadecimal
            cpnum = 0; // Inicializamos el valor numérico del CP

            if (dataGridView1.Rows.Count > 0)
            {
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    DataGridViewRow fila = dataGridView1.Rows[i];

                    // Convertimos cpnum a hexadecimal y lo asignamos a CP_counter
                    CP_counter = cpnum.ToString("X6");
                    fila.Cells["CP"].Value = CP_counter; // Asignamos el CP en la columna CP

                    // Obtenemos los valores de Etiqueta, Instrucción y Operando
                    string etiqueta = fila.Cells["ETIQUETA"].Value?.ToString();
                    string instruccion = fila.Cells["INSTRUCCION"].Value?.ToString();
                    string operando = fila.Cells["OPERANDO"].Value?.ToString();

                    // Verificación de etiqueta
                    // Verificación de etiqueta
                    if (!string.IsNullOrEmpty(etiqueta))
                    {
                        // Verificar si la instrucción es "START" y no agregar la primera etiqueta
                        if (instruccion == "START")
                        {
                            // No agregar la etiqueta en dataGridView2 ni a etiquetatamsim
                            int rowIndex = dataGridView3.Rows.Add();
                            dataGridView3.Rows[rowIndex].Cells["NUMEROBLOQUE"].Value = "0";
                            dataGridView3.Rows[rowIndex].Cells["NAMEBLOQUE"].Value = "Por omision";
                            dataGridView3.Rows[rowIndex].Cells["DIRINICIO"].Value = "000000";
                            dataGridView3.Rows[rowIndex].Cells["SIZEBLOQUE"].Value = CP_counter;
                            dataGridView3.Rows[rowIndex].Cells["CONTROLBLOQUE"].Value = control;
                            bloqueactual = 0;
                            fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                            fila.Cells["MODO_O_ERROR"].Value = codetext1;
                            fila.Cells["FORMATO"].Value = codetext1;
                            fila.Cells["SECCION"].Value = control;
                            dataGridView5.Rows.Add(etiqueta, "000000", control);
                        }
                    }

                    // Procesamiento de instrucción
                    if (!string.IsNullOrEmpty(instruccion))
                    {
                        if (instruccion == "START" || instruccion == "END" || instruccion == "BASE")
                        {
                            // No incrementar CP para estas instrucciones
                            fila.Cells["FORMATO"].Value = codetext1;
                            fila.Cells["MODO_O_ERROR"].Value = codetext1;
                            fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                            fila.Cells["SECCION"].Value = control;

                            // No se incrementa el CP para estas instrucciones
                            incrementocp = 0;
                            if (!etiqueta.Equals("") && instruccion == "BASE")
                            {
                                bool etiquetaExisteEnMismaSeccion = false;

                                // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                foreach (DataGridViewRow row in dataGridView2.Rows)
                                {
                                    if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                    {
                                        if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                        {
                                            etiquetaExisteEnMismaSeccion = true;
                                        }
                                        break;
                                    }
                                }

                                if (!etiquetaExisteEnMismaSeccion)
                                {
                                    // Si no existe en la misma sección, podemos agregarla
                                    Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                    etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                    dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                }
                                else
                                {
                                    // Si ya existe en la misma sección, marcamos error
                                    fila.Cells["MODO_O_ERROR"].Value = error2;
                                }
                            }

                            if (instruccion == "END")
                            {
                                if (dataGridView3.Rows.Count > 0)
                                {
                                    DataGridViewRow primeraFila = dataGridView3.Rows[0];
                                    primeraFila.Cells["SIZEBLOQUE"].Value = CP_counter;
                                }

                                // Buscar el primer CSECT anterior al END
                                string cpAnteriorACSECT = "000000"; // Valor por defecto
                                int incrementoEND = 0;
                                bool encontradoCSECT = false;

                                // Recorrer hacia atrás desde la fila actual (END) hasta el inicio
                                for (int j = i - 1; j >= 0; j--)
                                {
                                    DataGridViewRow filaAnterior = dataGridView1.Rows[j];
                                    string instruccionAnterior = filaAnterior.Cells["INSTRUCCION"].Value?.ToString();

                                    if (instruccionAnterior == "CSECT")
                                    {
                                        encontradoCSECT = true;
                                        // Tomar la fila anterior al CSECT (si existe)
                                        if (j > 0)
                                        {
                                            DataGridViewRow filaPreCSECT = dataGridView1.Rows[j - 1];
                                            cpAnteriorACSECT = filaPreCSECT.Cells["CP"].Value?.ToString() ?? "000000";

                                            // Determinar incremento basado en el formato de la fila anterior al CSECT
                                            string formatoPreCSECT = filaPreCSECT.Cells["FORMATO"].Value?.ToString();

                                            if (formatoPreCSECT == formato1) incrementoEND = 1;
                                            else if (formatoPreCSECT == formato2) incrementoEND = 2;
                                            else if (formatoPreCSECT == formato3) incrementoEND = 3;
                                            else if (formatoPreCSECT == formato4) incrementoEND = 4;
                                            else if (filaPreCSECT.Cells["INSTRUCCION"].Value?.ToString() == "RESW")
                                            {
                                                if (filaPreCSECT.Cells["OPERANDO"].Value.ToString().EndsWith("H"))
                                                {
                                                    // Operando hexadecimal
                                                    string hexValue = filaPreCSECT.Cells["OPERANDO"].Value.ToString().TrimEnd('H');
                                                    if (int.TryParse(hexValue, System.Globalization.NumberStyles.HexNumber, null, out int reswValue))
                                                    {
                                                        incrementoEND = reswValue * 3;

                                                    }
                                                }
                                                else
                                                {
                                                    // Operando decimal
                                                    if (int.TryParse(filaPreCSECT.Cells["OPERANDO"].Value.ToString(), out int decimalValue))
                                                    {
                                                        incrementoEND = decimalValue * 3;

                                                    }
                                                }
                                            }
                                            else if (formatoPreCSECT == codetext1) incrementoEND = 0;
                                        }
                                        break;
                                    }
                                }

                                // Si no se encontró CSECT, tomar el último CP antes del END y su formato
                                if (!encontradoCSECT)
                                {
                                    for (int j = i - 1; j >= 0; j--)
                                    {
                                        DataGridViewRow filaAnterior = dataGridView1.Rows[j];
                                        if (!string.IsNullOrEmpty(filaAnterior.Cells["CP"].Value?.ToString()))
                                        {
                                            cpAnteriorACSECT = filaAnterior.Cells["CP"].Value.ToString();

                                            // Determinar incremento basado en el formato de esta fila
                                            string formatoPreEND = filaAnterior.Cells["FORMATO"].Value?.ToString();

                                            if (formatoPreEND == formato1) incrementoEND = 1;
                                            else if (formatoPreEND == formato2) incrementoEND = 2;
                                            else if (formatoPreEND == formato3) incrementoEND = 3;
                                            else if (formatoPreEND == formato4) incrementoEND = 4;
                                            else if (formatoPreEND == codetext1) incrementoEND = 0;
                                            break;
                                        }
                                    }
                                }

                                // Convertir cpAnteriorACSECT a número, sumar el incremento y formatear
                                if (int.TryParse(cpAnteriorACSECT, NumberStyles.HexNumber, null, out int cpNum))
                                {
                                    cpNum += incrementoEND;
                                    CP_counter = cpNum.ToString("X6");
                                    fila.Cells["CP"].Value = CP_counter;
                                }
                                else
                                {
                                    fila.Cells["CP"].Value = cpAnteriorACSECT; // Si no se puede parsear, mantener el valor original
                                }

                                fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                fila.Cells["SECCION"].Value = "0";
                                // Detenemos el procesamiento al encontrar "END"
                                break;
                            }
                        }
                        else if (instruccion == "ORG")
                        {
                            // Procesar directiva ORG
                            if (operando.EndsWith("H"))
                            {
                                string hexValue = operando.TrimEnd('H');

                                if (int.TryParse(hexValue, NumberStyles.HexNumber, null, out int nuevoCP))
                                {
                                    cpnum = nuevoCP;
                                    CP_counter = cpnum.ToString("X6");
                                    fila.Cells["CP"].Value = CP_counter;
                                    fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                    incrementocp = 0;
                                    fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                    fila.Cells["SECCION"].Value = control;
                                }
                                else
                                {
                                    fila.Cells["MODO_O_ERROR"].Value = error1;
                                }
                            }
                            else if (!string.IsNullOrEmpty(operando))
                            {
                                Console.WriteLine($"Intentando convertir decimal: '{operando}'");

                                if (int.TryParse(operando, out int nuevoCP))
                                {
                                    cpnum = nuevoCP;
                                    CP_counter = cpnum.ToString("X6");
                                    fila.Cells["CP"].Value = CP_counter;
                                    fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                    incrementocp = 0;
                                    fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                    fila.Cells["SECCION"].Value = control;
                                }
                                else
                                {
                                    fila.Cells["MODO_O_ERROR"].Value = error1;
                                }
                            }
                        }
                        else if (instruccionesformat1.Contains(instruccion))
                        {
                            fila.Cells["FORMATO"].Value = formato1;
                            if (operando == "")
                            {
                                incrementocp = 1; // Ajuste según el formato
                                fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                fila.Cells["SECCION"].Value = control;
                                if (!etiqueta.Equals(""))
                                {
                                    bool etiquetaExisteEnMismaSeccion = false;

                                    // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                    foreach (DataGridViewRow row in dataGridView2.Rows)
                                    {
                                        if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                        {
                                            if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                            {
                                                etiquetaExisteEnMismaSeccion = true;
                                            }
                                            break;
                                        }
                                    }

                                    if (!etiquetaExisteEnMismaSeccion)
                                    {
                                        // Si no existe en la misma sección, podemos agregarla
                                        Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                        etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                        dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                    }
                                    else
                                    {
                                        // Si ya existe en la misma sección, marcamos error
                                        fila.Cells["MODO_O_ERROR"].Value = error2;
                                    }
                                }
                            }
                            else
                            {
                                incrementocp = 0;
                                fila.Cells["MODO_O_ERROR"].Value = error1;
                            }
                        }//formato1
                        else if (instruccionesformat2.Contains(instruccion))
                        {
                            // Verificar si la instrucción contiene 1 o 2 banderas
                            int contadorBanderas = 0;
                            foreach (string bandera in banderas)
                            {
                                if (instruccion.Contains(bandera))
                                {
                                    contadorBanderas++;
                                }
                            }

                            // Si contiene al menos 1 o hasta 2 banderas
                            if (contadorBanderas > 0 && contadorBanderas <= 2)
                            {
                                fila.Cells["FORMATO"].Value = formato2;
                                incrementocp = 2;
                                fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                fila.Cells["SECCION"].Value = control;
                                if (!etiqueta.Equals(""))
                                {
                                    bool etiquetaExisteEnMismaSeccion = false;

                                    // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                    foreach (DataGridViewRow row in dataGridView2.Rows)
                                    {
                                        if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                        {
                                            if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                            {
                                                etiquetaExisteEnMismaSeccion = true;
                                            }
                                            break;
                                        }
                                    }

                                    if (!etiquetaExisteEnMismaSeccion)
                                    {
                                        // Si no existe en la misma sección, podemos agregarla
                                        Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                        etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                        dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                    }
                                    else
                                    {
                                        // Si ya existe en la misma sección, marcamos error
                                        fila.Cells["MODO_O_ERROR"].Value = error2;
                                    }
                                }
                            }
                            else
                            {
                                incrementocp = 0; // Si no cumple la condición, incrementar CP en 0
                                fila.Cells["MODO_O_ERROR"].Value = error1;
                            }
                        }//formato2
                        else if (instruccionesformat3.Contains(instruccion))
                        {
                            fila.Cells["FORMATO"].Value = formato3;
                            incrementocp = 3;
                            if (fila.Cells["OPERANDO"].Value.ToString().Contains(inmediato))
                            {
                                fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                fila.Cells["MODO_O_ERROR"].Value = codetext4;
                                fila.Cells["SECCION"].Value = control;
                            }
                            else if (fila.Cells["OPERANDO"].Value.ToString().Contains(indirecto))
                            {
                                fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                fila.Cells["MODO_O_ERROR"].Value = codetext3;
                                fila.Cells["SECCION"].Value = control;
                            }
                            else
                            {
                                fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                fila.Cells["MODO_O_ERROR"].Value = codetext2;
                                fila.Cells["SECCION"].Value = control;
                            }
                            if (!etiqueta.Equals(""))
                            {
                                bool etiquetaExisteEnMismaSeccion = false;

                                // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                foreach (DataGridViewRow row in dataGridView2.Rows)
                                {
                                    if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                    {
                                        if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                        {
                                            etiquetaExisteEnMismaSeccion = true;
                                        }
                                        break;
                                    }
                                }

                                if (!etiquetaExisteEnMismaSeccion)
                                {
                                    // Si no existe en la misma sección, podemos agregarla
                                    Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                    etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                    dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                }
                                else
                                {
                                    // Si ya existe en la misma sección, marcamos error
                                    fila.Cells["MODO_O_ERROR"].Value = error2;
                                }
                            }
                        }//formato3
                        else if (instruccionesformat4.Contains(instruccion))
                        {
                            fila.Cells["FORMATO"].Value = formato4;
                            incrementocp = 4;
                            if (fila.Cells["OPERANDO"].Value.ToString().Contains(inmediato))
                            {
                                fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                fila.Cells["MODO_O_ERROR"].Value = codetext4;
                                fila.Cells["SECCION"].Value = control;
                            }
                            else if (fila.Cells["OPERANDO"].Value.ToString().Contains(indirecto))
                            {
                                fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                fila.Cells["MODO_O_ERROR"].Value = codetext3;
                                fila.Cells["SECCION"].Value = control;
                            }
                            else
                            {
                                fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                fila.Cells["MODO_O_ERROR"].Value = codetext2;
                                fila.Cells["SECCION"].Value = control;
                            }
                            if (!etiqueta.Equals(""))
                            {
                                bool etiquetaExisteEnMismaSeccion = false;

                                // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                foreach (DataGridViewRow row in dataGridView2.Rows)
                                {
                                    if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                    {
                                        if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                        {
                                            etiquetaExisteEnMismaSeccion = true;
                                        }
                                        break;
                                    }
                                }

                                if (!etiquetaExisteEnMismaSeccion)
                                {
                                    // Si no existe en la misma sección, podemos agregarla
                                    Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                    etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                    dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                }
                                else
                                {
                                    // Si ya existe en la misma sección, marcamos error
                                    fila.Cells["MODO_O_ERROR"].Value = error2;
                                }
                            }
                        }//formato4
                        else if (instruccion == "RESW")
                        {
                            if (!string.IsNullOrEmpty(operando))
                            {
                                if (operando.EndsWith("H"))
                                {
                                    // Operando hexadecimal
                                    string hexValue = operando.TrimEnd('H');
                                    if (int.TryParse(hexValue, System.Globalization.NumberStyles.HexNumber, null, out int reswValue))
                                    {
                                        incrementocp = reswValue * 3;
                                        fila.Cells["FORMATO"].Value = codetext1;
                                        fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                        fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                        fila.Cells["SECCION"].Value = control;
                                        if (!etiqueta.Equals(""))
                                        {
                                            bool etiquetaExisteEnMismaSeccion = false;

                                            // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                            foreach (DataGridViewRow row in dataGridView2.Rows)
                                            {
                                                if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                                {
                                                    if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                                    {
                                                        etiquetaExisteEnMismaSeccion = true;
                                                    }
                                                    break;
                                                }
                                            }

                                            if (!etiquetaExisteEnMismaSeccion)
                                            {
                                                // Si no existe en la misma sección, podemos agregarla
                                                Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                                etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                                dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                            }
                                            else
                                            {
                                                // Si ya existe en la misma sección, marcamos error
                                                fila.Cells["MODO_O_ERROR"].Value = error2;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        fila.Cells["MODO_O_ERROR"].Value = error1;
                                        fila.Cells["FORMATO"].Value = codetext1;
                                        incrementocp = 0;
                                    }
                                }
                                else
                                {
                                    // Operando decimal
                                    if (int.TryParse(operando, out int decimalValue))
                                    {
                                        incrementocp = decimalValue * 3;
                                        fila.Cells["FORMATO"].Value = codetext1;
                                        fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                        fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                        fila.Cells["SECCION"].Value = control;
                                        if (!etiqueta.Equals(""))
                                        {
                                            bool etiquetaExisteEnMismaSeccion = false;

                                            // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                            foreach (DataGridViewRow row in dataGridView2.Rows)
                                            {
                                                if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                                {
                                                    if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                                    {
                                                        etiquetaExisteEnMismaSeccion = true;
                                                    }
                                                    break;
                                                }
                                            }

                                            if (!etiquetaExisteEnMismaSeccion)
                                            {
                                                // Si no existe en la misma sección, podemos agregarla
                                                Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                                etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                                dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                            }
                                            else
                                            {
                                                // Si ya existe en la misma sección, marcamos error
                                                fila.Cells["MODO_O_ERROR"].Value = error2;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        fila.Cells["MODO_O_ERROR"].Value = error1;
                                        fila.Cells["FORMATO"].Value = codetext1;
                                        incrementocp = 0;
                                    }
                                }
                            }
                            else
                            {
                                fila.Cells["MODO_O_ERROR"].Value = error1;
                                fila.Cells["FORMATO"].Value = codetext1;
                                incrementocp = 0;
                            }
                        }

                        else if (instruccion == "RESB")
                        {
                            if (!string.IsNullOrEmpty(operando))
                            {
                                if (operando.EndsWith("H"))
                                {
                                    // Operando hexadecimal
                                    string hexValue = operando.TrimEnd('H');
                                    if (int.TryParse(hexValue, System.Globalization.NumberStyles.HexNumber, null, out int resbValue))
                                    {
                                        incrementocp = resbValue;
                                        fila.Cells["FORMATO"].Value = codetext1;
                                        fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                        fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                        fila.Cells["SECCION"].Value = control;
                                        if (!etiqueta.Equals(""))
                                        {
                                            bool etiquetaExisteEnMismaSeccion = false;

                                            // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                            foreach (DataGridViewRow row in dataGridView2.Rows)
                                            {
                                                if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                                {
                                                    if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                                    {
                                                        etiquetaExisteEnMismaSeccion = true;
                                                    }
                                                    break;
                                                }
                                            }

                                            if (!etiquetaExisteEnMismaSeccion)
                                            {
                                                // Si no existe en la misma sección, podemos agregarla
                                                Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                                etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                                dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                            }
                                            else
                                            {
                                                // Si ya existe en la misma sección, marcamos error
                                                fila.Cells["MODO_O_ERROR"].Value = error2;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        fila.Cells["MODO_O_ERROR"].Value = error1;
                                        incrementocp = 0;
                                        fila.Cells["FORMATO"].Value = codetext1;
                                    }
                                }
                                else
                                {
                                    // Operando decimal
                                    if (int.TryParse(operando, out int decimalValue))
                                    {
                                        incrementocp = decimalValue;
                                        fila.Cells["FORMATO"].Value = codetext1;
                                        fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                        fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                        fila.Cells["SECCION"].Value = control;
                                        if (!etiqueta.Equals(""))
                                        {
                                            bool etiquetaExisteEnMismaSeccion = false;

                                            // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                            foreach (DataGridViewRow row in dataGridView2.Rows)
                                            {
                                                if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                                {
                                                    if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                                    {
                                                        etiquetaExisteEnMismaSeccion = true;
                                                    }
                                                    break;
                                                }
                                            }

                                            if (!etiquetaExisteEnMismaSeccion)
                                            {
                                                // Si no existe en la misma sección, podemos agregarla
                                                Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                                etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                                dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                            }
                                            else
                                            {
                                                // Si ya existe en la misma sección, marcamos error
                                                fila.Cells["MODO_O_ERROR"].Value = error2;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        fila.Cells["MODO_O_ERROR"].Value = error1;
                                        incrementocp = 0;
                                        fila.Cells["FORMATO"].Value = codetext1;
                                    }
                                }
                            }
                            else
                            {
                                fila.Cells["MODO_O_ERROR"].Value = error1;
                                incrementocp = 0;
                                fila.Cells["FORMATO"].Value = codetext1;
                            }
                        }
                        else if (instruccion == "WORD")
                        {
                            // La instrucción WORD suma 3 al CP
                            incrementocp = 3;
                            fila.Cells["FORMATO"].Value = codetext1;
                            fila.Cells["MODO_O_ERROR"].Value = codetext1;
                            fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                            fila.Cells["SECCION"].Value = control;
                            if (!etiqueta.Equals(""))
                            {
                                bool etiquetaExisteEnMismaSeccion = false;

                                // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                foreach (DataGridViewRow row in dataGridView2.Rows)
                                {
                                    if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                    {
                                        if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                        {
                                            etiquetaExisteEnMismaSeccion = true;
                                        }
                                        break;
                                    }
                                }

                                if (!etiquetaExisteEnMismaSeccion)
                                {
                                    // Si no existe en la misma sección, podemos agregarla
                                    Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                    etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                    dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                }
                                else
                                {
                                    // Si ya existe en la misma sección, marcamos error
                                    fila.Cells["MODO_O_ERROR"].Value = error2;
                                }
                            }
                        }
                        else if (instruccion == "BYTE")
                        {
                            if (!string.IsNullOrEmpty(operando))
                            {
                                if (operando.StartsWith("C'") && operando.EndsWith("'"))
                                {
                                    // Formato de caracteres C'caracteres'
                                    string caracteres = operando.Substring(2, operando.Length - 3);
                                    incrementocp = caracteres.Length;
                                    fila.Cells["FORMATO"].Value = codetext1;
                                    fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                    fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                    fila.Cells["SECCION"].Value = control;
                                    if (!etiqueta.Equals(""))
                                    {
                                        bool etiquetaExisteEnMismaSeccion = false;

                                        // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                        foreach (DataGridViewRow row in dataGridView2.Rows)
                                        {
                                            if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                            {
                                                if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                                {
                                                    etiquetaExisteEnMismaSeccion = true;
                                                }
                                                break;
                                            }
                                        }

                                        if (!etiquetaExisteEnMismaSeccion)
                                        {
                                            // Si no existe en la misma sección, podemos agregarla
                                            Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                            etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                            dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                        }
                                        else
                                        {
                                            // Si ya existe en la misma sección, marcamos error
                                            fila.Cells["MODO_O_ERROR"].Value = error2;
                                        }
                                    }
                                }
                                else if (operando.StartsWith("X'") && operando.EndsWith("'"))
                                {
                                    // Formato hexadecimal X'AFDE012'
                                    string hexValue = operando.Substring(2, operando.Length - 3);
                                    int length = hexValue.Length;

                                    // Ajustamos la longitud a par
                                    if (length % 2 != 0)
                                    {
                                        length++;
                                    }
                                    incrementocp = length / 2;
                                    fila.Cells["FORMATO"].Value = codetext1;
                                    fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                    fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                    fila.Cells["SECCION"].Value = control;
                                    if (!etiqueta.Equals(""))
                                    {
                                        bool etiquetaExisteEnMismaSeccion = false;

                                        // Verificar si la etiqueta existe en dataGridView2 y en qué sección
                                        foreach (DataGridViewRow row in dataGridView2.Rows)
                                        {
                                            if (row.Cells["DIRECCION"].Value?.ToString() == etiqueta)
                                            {
                                                if (row.Cells["CONTROLSE"].Value?.ToString() == control.ToString())
                                                {
                                                    etiquetaExisteEnMismaSeccion = true;
                                                }
                                                break;
                                            }
                                        }

                                        if (!etiquetaExisteEnMismaSeccion)
                                        {
                                            // Si no existe en la misma sección, podemos agregarla
                                            Array.Resize(ref etiquetatamsim, etiquetatamsim.Length + 1);
                                            etiquetatamsim[etiquetatamsim.Length - 1] = $"{etiqueta}";
                                            dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                        }
                                        else
                                        {
                                            // Si ya existe en la misma sección, marcamos error
                                            fila.Cells["MODO_O_ERROR"].Value = error2;
                                        }
                                    }
                                }
                                else
                                {
                                    // Error en formato de BYTE
                                    fila.Cells["MODO_O_ERROR"].Value = error1;
                                    incrementocp = 0;
                                }
                            }
                            else
                            {
                                fila.Cells["MODO_O_ERROR"].Value = error1;
                                incrementocp = 0;
                            }
                        }
                        else
                        {
                            // Si no se reconoce la instrucción, se asigna codetext1 a FORMATO
                            fila.Cells["FORMATO"].Value = codetext1;
                            fila.Cells["MODO_O_ERROR"].Value = error3;
                            incrementocp = 0;
                        }
                        if (instruccion == "EQU")
                        {
                            // Si el operando es un asterisco, asignar el valor del CP actual
                            if (operando == "*")
                            {
                                // Insertar la etiqueta en TABSIM con el valor del CP actual
                                dataGridView2.Rows.Add(etiqueta, CP_counter, "R", bloqueactual.ToString(), "No", control);
                                fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                fila.Cells["FORMATO"].Value = codetext1;
                                fila.Cells["SECCION"].Value = control;
                                incrementocp = 0;
                            }
                            else
                            {
                                string valorEQU = EvaluarEQU(operando);
                                string tipo = "";
                                string resultado = "";
                                if (valorEQU == "Error")
                                {
                                    tipo = "A";
                                    resultado = "FFFFFF";
                                    fila.Cells["MODO_O_ERROR"].Value = "Error: expresión invalida";
                                    fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                }
                                else
                                {
                                    tipo = DeterminarTipoExpresion(operando);
                                    if (tipo == "Error")
                                    {
                                        tipo = "A";
                                        resultado = "FFFFFF";
                                        fila.Cells["MODO_O_ERROR"].Value = "Error: expresión invalida";
                                        fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                    }
                                    else
                                    {
                                        resultado = valorEQU.PadLeft(6, '0');
                                        fila.Cells["MODO_O_ERROR"].Value = codetext1;
                                        fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                                    }
                                }

                                // Agregamos el símbolo en TABSIM con el valor de EQU y su tipo
                                dataGridView2.Rows.Add(etiqueta, resultado, tipo, bloqueactual.ToString(), "No", control);

                                // No se incrementa el CP para EQU
                                fila.Cells["FORMATO"].Value = codetext1;
                                fila.Cells["SECCION"].Value = control;
                                incrementocp = 0;
                            }
                        }
                        if (instruccion == "USE")
                        {
                            string nombreBloque = string.IsNullOrEmpty(operando) ? "Por omision" : operando;
                            string numeroBloqueExistente = ObtenerNumeroBloque(nombreBloque);

                            if (numeroBloqueExistente == null)
                            {
                                // NUEVO BLOQUE
                                bloqueactual = ObtenerSiguienteNumeroBloque();
                                int rowIndex = dataGridView3.Rows.Add();
                                dataGridView3.Rows[rowIndex].Cells["NUMEROBLOQUE"].Value = bloqueactual.ToString();
                                dataGridView3.Rows[rowIndex].Cells["NAMEBLOQUE"].Value = nombreBloque;
                                dataGridView3.Rows[rowIndex].Cells["DIRINICIO"].Value = "000000";
                                dataGridView3.Rows[rowIndex].Cells["SIZEBLOQUE"].Value = CP_counter;
                                dataGridView3.Rows[rowIndex].Cells["CONTROLBLOQUE"].Value = control;
                                cpnum = 0;
                            }
                            else
                            {
                                // BLOQUE EXISTENTE
                                bloqueactual = int.Parse(numeroBloqueExistente);
                                var (ultimoCP, ultimoIncremento) = ObtenerUltimoCPYIncrementoDelBloque(nombreBloque);
                                cpnum = string.IsNullOrEmpty(ultimoCP) ? 0 : Convert.ToInt32(ultimoCP, 16);
                                cpnum += ultimoIncremento;
                            }

                            CP_counter = cpnum.ToString("X6");
                            fila.Cells["CP"].Value = CP_counter;
                            fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                            fila.Cells["MODO_O_ERROR"].Value = codetext1;
                            fila.Cells["SECCION"].Value = control;
                            incrementocp = 0;
                        }
                        if (instruccion == "CSECT")
                        {
                            incrementocp = 0;

                            // Actualizar bloques
                            if (bloqueactual != 0)
                            {
                                actualizadireccion(bloqueactual.ToString(), CP_counter, control);
                                lastdircontrol = CP_counter;
                                bloqueactual = 0;
                                fila.Cells["CP"].Value = "000000";
                            }

                            control = control + 1;

                            // Registrar nueva sección de control
                            dataGridView5.Rows.Add(etiqueta, "000000", control);
                            actualiabloques();

                            // Reiniciar contadores
                            bloqueactual = 0;
                            CP_counter = "000000";
                            cpnum = 0;
                            int rowIndex = dataGridView3.Rows.Add();
                            dataGridView3.Rows[rowIndex].Cells["NUMEROBLOQUE"].Value = "0";
                            dataGridView3.Rows[rowIndex].Cells["NAMEBLOQUE"].Value = "Por omision";
                            dataGridView3.Rows[rowIndex].Cells["DIRINICIO"].Value = "000000";
                            dataGridView3.Rows[rowIndex].Cells["SIZEBLOQUE"].Value = CP_counter;
                            dataGridView3.Rows[rowIndex].Cells["CONTROLBLOQUE"].Value = control;

                            fila.Cells["CP"].Value = "000000";
                            fila.Cells["FORMATO"].Value = codetext1;
                            fila.Cells["MODO_O_ERROR"].Value = codetext1;
                            fila.Cells["CODOB"].Value = codetext1;
                            fila.Cells["ERRORESCODOB"].Value = codetext1;
                            fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                            fila.Cells["SECCION"].Value = control;
                        }
                        else if (instruccion == "EXTREF")
                        {
                            string data = operando;
                            data = operando.Replace(",", " ").Replace("+", " ")
                                         .Replace("-", " ").Replace("(", " ").Replace(")", " ").Replace("/", " ")
                                         .Replace("*", " ");

                            if (data != "")
                            {
                                string[] resultado = data.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                                foreach (string item in resultado)
                                {
                                    dataGridView2.Rows.Add(item, codetext1, codetext1, codetext1, "Si", control);
                                }
                            }
                            fila.Cells["FORMATO"].Value = codetext1;
                            fila.Cells["MODO_O_ERROR"].Value = codetext1;
                            fila.Cells["CODOB"].Value = codetext1;
                            fila.Cells["ERRORESCODOB"].Value = codetext1;
                            fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                            fila.Cells["SECCION"].Value = control;
                        }
                        else if (instruccion == "EXTDEF")
                        {
                            incrementocp = 0;
                            fila.Cells["FORMATO"].Value = codetext1;
                            fila.Cells["MODO_O_ERROR"].Value = codetext1;
                            fila.Cells["CODOB"].Value = codetext1;
                            fila.Cells["ERRORESCODOB"].Value = codetext1;
                            fila.Cells["BLOQUE"].Value = bloqueactual.ToString();
                            fila.Cells["SECCION"].Value = control;
                        }
                    }

                    // Convertimos cpnum a hexadecimal antes de incrementar
                    cpnum += incrementocp;
                }
            }
            CalcularTamanosBloques();
            CalcularDireccionesRelativas();

            ActualizarTamanioPrograma();
            DataGridViewRow rowEND = dataGridView1.Rows[dataGridView1.RowCount - 2];
            rowEND.Cells["BLOQUE"].Value = "0";
            paso2 paso2 = new paso2(this); // Pasar el formulario completo
            paso2.Ejecutar(); // Método para realizar las tareas necesarias
            ProgramaObjeto programaObjeto = new ProgramaObjeto(this);
            programaObjeto.Ejecutar();
        }

        private void guardarArchivoIntermedioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Crear una instancia de SaveFileDialog
            SaveFileDialog saveFileDialog = new SaveFileDialog();

            // Configurar propiedades del cuadro de diálogo
            saveFileDialog.Filter = "Archivos de texto (*.txt)|*.txt"; // Solo permite guardar como .txt
            saveFileDialog.Title = "Guardar archivo de texto";
            saveFileDialog.FileName = "output.txt"; // Nombre de archivo por defecto

            // Verificar si el usuario selecciona una ruta para guardar
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Guardar el contenido de DataGridView1 en el archivo
                string ruta1 = saveFileDialog.FileName; // Ruta seleccionada por el usuario
                GuardarDataGridView1EnArchivo(ruta1);

                // Crear otro SaveFileDialog para DataGridView2
                SaveFileDialog saveFileDialog2 = new SaveFileDialog();
                saveFileDialog2.Filter = "Archivos de texto (*.txt)|*.txt"; // Solo permite guardar como .txt
                saveFileDialog2.Title = "Guardar archivo de texto";
                saveFileDialog2.FileName = "output2.txt"; // Nombre de archivo por defecto

                // Verificar si el usuario selecciona una ruta para guardar
                if (saveFileDialog2.ShowDialog() == DialogResult.OK)
                {
                    // Guardar el contenido de DataGridView2 en el archivo
                    string ruta2 = saveFileDialog2.FileName;
                    GuardarDataGridView2EnArchivo(ruta2);

                    SaveFileDialog saveFileDialog3 = new SaveFileDialog();
                    saveFileDialog3.Filter = "Archivos de texto (*.txt)|*.txt";
                    saveFileDialog3.Title = "Guardar archivo de texto";
                    saveFileDialog3.FileName = "output3.txt";

                    if (saveFileDialog3.ShowDialog() == DialogResult.OK)
                    {
                        string ruta3 = saveFileDialog3.FileName;
                        GuardarDataGridView3EnArchivo(ruta3);
                    }
                }
            }
        }

        private void guardarProgramaObjetoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Obtener todas las líneas del RichTextBox
            string[] lineas = richTextBox2.Lines;

            List<string> archivoActual = new List<string>();
            int contadorArchivos = 0;

            // Crear y configurar SaveFileDialog para la carpeta de destino
            FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
            folderBrowserDialog.Description = "Seleccione la carpeta donde guardar los archivos .obj";

            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                string carpetaDestino = folderBrowserDialog.SelectedPath;

                foreach (string linea in lineas)
                {
                    // Si la línea comienza con "H" y ya hay contenido en el archivo actual, guardarlo
                    if (linea.StartsWith("H") && archivoActual.Count > 0)
                    {
                        GuardarArchivo(archivoActual, carpetaDestino, contadorArchivos);
                        contadorArchivos++;
                        archivoActual.Clear();
                    }

                    archivoActual.Add(linea);

                    // Si la línea comienza con "E", guardar el archivo actual
                    if (linea.StartsWith("E"))
                    {
                        GuardarArchivo(archivoActual, carpetaDestino, contadorArchivos);
                        contadorArchivos++;
                        archivoActual.Clear();
                    }
                }

                // Guardar cualquier contenido restante (por si no terminó con "E")
                if (archivoActual.Count > 0)
                {
                    GuardarArchivo(archivoActual, carpetaDestino, contadorArchivos);
                }

                MessageBox.Show($"Se han guardado {contadorArchivos} archivos en la carpeta seleccionada.",
                              "Guardado Exitoso",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);
            }
        }

        private void GuardarArchivo(List<string> lineas, string carpetaDestino, int numeroArchivo)
        {
            if (lineas.Count == 0) return;

            // Generar nombre de archivo basado en el primer registro "H" o un número secuencial
            string nombreArchivo = lineas.FirstOrDefault(l => l.StartsWith("H"))?.Substring(0, Math.Min(8, lineas[0].Length)).Trim() ?? $"archivo_{numeroArchivo}";
            string rutaCompleta = Path.Combine(carpetaDestino, $"{nombreArchivo}.obj");

            // Escribir todas las líneas en el archivo
            File.WriteAllLines(rutaCompleta, lineas);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Error: El campo INSTRUCCION no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Desactivar la fila de nuevos registros (si existe)
            dataGridView1.AllowUserToAddRows = false;

            int contador = dataGridView1.Rows.Count + 1;

            // Agregar la fila correctamente
            int rowIndex = dataGridView1.Rows.Add();
            dataGridView1.Rows[rowIndex].Cells["contador"].Value = contador;
            dataGridView1.Rows[rowIndex].Cells["ETIQUETA"].Value = textBox1.Text;
            dataGridView1.Rows[rowIndex].Cells["INSTRUCCION"].Value = textBox2.Text;
            dataGridView1.Rows[rowIndex].Cells["OPERANDO"].Value = textBox3.Text;

            // Volver a activar la fila de nuevos registros (opcional)
            dataGridView1.AllowUserToAddRows = true;

            // Limpiar TextBox
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }
        // Métodos adicionales para CSECT
        private string BuscarDirControl(string namebloque)
        {
            foreach (DataGridViewRow row in dataGridView5.Rows)
            {
                if (row.Cells["CONTROLSECCION"].Value?.ToString() == namebloque)
                {
                    return row.Cells["TAMSECCION"].Value?.ToString();
                }
            }
            return null;
        }

        private void actualizartamsecccion(string dir, string namebloque)
        {
            foreach (DataGridViewRow row in dataGridView5.Rows)
            {
                if (row.Cells["CONTROLSECCION"].Value?.ToString() == namebloque)
                {
                    row.Cells["TAMSECCION"].Value = dir;
                }
            }
        }

        private string BUSCAREND()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["INSTRUCCION"].Value?.ToString() == "END")
                {
                    return row.Cells["OPERANDO"].Value?.ToString();
                }
            }
            return null;
        }
        // Método para actualizar direcciones (similar al de principal)
        public void actualizadireccion(string ba, string cp, int c)
        {
            foreach (DataGridViewRow row in dataGridView3.Rows)
            {
                if (row.Cells["NUMEROBLOQUE"].Value?.ToString() == ba &&
                    row.Cells["CONTROLBLOQUE"].Value?.ToString() == c.ToString())
                {
                    row.Cells["SIZEBLOQUE"].Value = cp;
                }
            }
        }

        // Método para actualizar bloques (similar al de principal)
        private void actualiabloques()
        {
            int currentControl = -1;
            string dirInicio = "000000";

            for (int i = 0; i < dataGridView3.Rows.Count; i++)
            {
                DataGridViewRow fila = dataGridView3.Rows[i];
                int bloqueControl = Convert.ToInt32(fila.Cells["CONTROLBLOQUE"].Value?.ToString() ?? "0");

                // Reiniciar direcciones para cada nueva sección de control
                if (bloqueControl != currentControl)
                {
                    currentControl = bloqueControl;
                    dirInicio = "000000"; // Cada sección empieza en 0
                }

                if (fila.Cells["NAMEBLOQUE"].Value?.ToString() == "Por omision")
                {
                    fila.Cells["DIRINICIO"].Value = "000000";
                }
                else
                {
                    // Solo calculamos nueva dirección si no es "Por omision"
                    string prevSize = dataGridView3.Rows[i - 1].Cells["SIZEBLOQUE"].Value?.ToString();
                    int prevSizeInt = Convert.ToInt32(prevSize, 16);
                    int dirInicioInt = Convert.ToInt32(dirInicio, 16);

                    dirInicio = (dirInicioInt + prevSizeInt).ToString("X6");
                    fila.Cells["DIRINICIO"].Value = dirInicio;
                }

                // Actualizar tamaño de sección en dataGridView5
                actualizartamsecccion(dirInicio, bloqueControl.ToString());
            }
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            Cargador_Ligador carga = new Cargador_Ligador();
            carga.Show();
        }
    }
}
