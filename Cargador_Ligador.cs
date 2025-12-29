using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Practica03
{
    public partial class Cargador_Ligador : Form
    {
        string fileopen;//donde se guardan los datos
        string diropen; //ubicacion de carga
        string filesave;//ubicacion de donde se guardara
        string fileEND; //datos que se van a guardar
        public int tipo = 0;
        public string CO = "";
        public string DIRPROG;
        public string DIRSC;
        public string LONSC;
        public string DIREJ;
        public Cargador_Ligador()
        {
            InitializeComponent();
            tipo = 0;
            CO = "";
            DIRPROG = "";
            DIRSC = "";
            LONSC = "";
            DIREJ = "";
        }

        private void cargarArchivoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Crear una instancia de OpenFileDialog
            OpenFileDialog openFileDialog = new OpenFileDialog();

            // Configurar propiedades del cuadro de diálogo
            openFileDialog.Filter = "Archivos de texto (*.obj)|*.obj"; // Solo muestra archivos .txt
            openFileDialog.Title = "Seleccione un archivo objeto";

            // Verificar si el usuario selecciona un archivo
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Obtener la ruta del archivo seleccionado
                string filePath = openFileDialog.FileName;
                diropen = filePath;
                // Llamar a la función para leer el archivo con la ruta seleccionada
                fileopen = ReadFile(filePath);
            }
            int band = CargarRegistrosEnNuevoDataGridView(fileopen);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string input = textBox1.Text;

            // Intentamos parsear el texto ingresado como hexadecimal
            bool isHex = Int32.TryParse(input, System.Globalization.NumberStyles.HexNumber, null, out int result);

            if (isHex)
            {
                // Si es un número hexadecimal válido, ejecutamos Paso1
                CO = input;
                CO = input.PadLeft(6, '0');
                Paso1(CO);
                Paso2(CO);
                MessageBox.Show("El valor ingresado es válido: " + CO);
            }
            else
            {
                // Si no es un número hexadecimal válido, mostramos el mensaje de error
                MessageBox.Show("Error: El valor ingresado no es un número hexadecimal válido.");
            }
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
        private int CargarRegistrosEnNuevoDataGridView(string datos)
        {
            // Dividir la entrada en palabras separadas por espacios o saltos de línea
            // Dividir la entrada en líneas separadas por saltos de línea
            string[] partes = datos.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);

            // Inicializar el contador
            int contador = 1;

            // Procesar cada palabra/instrucción
            foreach (string registro in partes)
            {
                if (!string.IsNullOrWhiteSpace(registro))
                {
                    // Agregar cada registro como nueva fila en el DataGridView
                    dataGridView1.Rows.Add(contador.ToString(), registro);

                    // Incrementar el contador
                    contador++;
                }
            }

            return 1; // Indicar éxito
        }
        private void Paso1(string COO)
        {
            DIRPROG = COO;
            DIRSC = DIRPROG;
            if (dataGridView1.Rows.Count > 0)
            {
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    DataGridViewRow fila = dataGridView1.Rows[i];
                    string registro = fila.Cells["REGISTROS"].Value?.ToString();
                    string primerCaracter = "";
                    // Leer el primer string (en este caso, el primer carácter)
                    if (registro != null)
                        primerCaracter = registro.Substring(0, 1);  // "H"
                    if (primerCaracter == "H")
                    {
                        // Leer los siguientes 5 caracteres (espacio incluido)
                        string siguienteCadena = registro.Substring(1, 6);  // "PROG  " (6 caracteres después de H)

                        string verifica_seccion = BuscarSeccion(siguienteCadena);
                        //string verifica_simbolo = BuscarSimbolo(registro);
                        if (verifica_seccion != null)
                        {
                            MessageBox.Show("Error; simbolo externo duplicado");
                            Close();
                        }

                        else
                        {
                            // Leer los siguientes 6 caracteres (esto sería "000000")
                            string primerosSeis = registro.Substring(7, 6);  // "000000"

                            // Leer los últimos 6 caracteres (esto sería "00100B")
                            string ultimosSeis = registro.Substring(13, 6);  // "00100B"
                            LONSC = ultimosSeis;
                            siguienteCadena = siguienteCadena.Replace("_", "");


                            dataGridView3.Rows.Add(siguienteCadena, "------", DIRSC, LONSC);
                        }
                    }
                    else if (primerCaracter == "D")
                    {
                        // Índice inicial para ir recorriendo el registro
                        int indice = 1;

                        while (indice < registro.Length)
                        {
                            // Leer los primeros 6 caracteres (siguiente cadena)
                            string siguienteCadena = registro.Substring(indice, Math.Min(6, registro.Length - indice)).Trim();
                            indice += 6; // Avanzar 6 posiciones

                            // Validar si todavía hay caracteres para leer la dirección
                            if (indice >= registro.Length) break;

                            // Leer los siguientes 6 caracteres (primerosSeis)
                            string primerosSeis = registro.Substring(indice, Math.Min(6, registro.Length - indice)).Trim();
                            indice += 6; // Avanzar 6 posiciones

                            // Verificar si el símbolo ya existe
                            string verificaSimbolo = BuscarSimbolo(siguienteCadena);
                            if (verificaSimbolo != null)
                            {
                                MessageBox.Show("Error: símbolo externo duplicado");
                                Close();
                                return; // Salir del bucle si hay un error
                            }
                            else
                            {
                                // Construir la dirección total
                                string DIRECCION_TOTAL = DIRSC + "+" + primerosSeis;
                                string evaluar = EvaluarExpresionHex(DIRECCION_TOTAL);
                                // Asegurarse de que siguienteCadena siempre tenga 6 caracteres
                                siguienteCadena = siguienteCadena.PadRight(6, ' ');
                                siguienteCadena = siguienteCadena.Replace("_", "");

                                // Agregar la fila al DataGridView
                                dataGridView3.Rows.Add("------", siguienteCadena, evaluar, "------");
                            }
                        }
                    }
                    else if (primerCaracter == "E")
                    {
                        DIRSC = DIRSC + "+" + LONSC;
                        DIRSC = EvaluarExpresionHex(DIRSC);
                    }
                }
            }
        }
        private void Paso2(string COO)
        {
            DIRPROG = DIRPROG;
            DIRSC = DIRPROG;
            if (dataGridView1.Rows.Count > 0)
            {
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    DataGridViewRow fila = dataGridView1.Rows[i];
                    string registro = fila.Cells["REGISTROS"].Value?.ToString();
                    string primerCaracter = "";
                    // Leer el primer string (en este caso, el primer carácter)
                    if (registro != null)
                        primerCaracter = registro.Substring(0, 1);  // "H"
                    //REGISTRO H
                    if (primerCaracter == "H")
                    {
                        // Leer los siguientes 5 caracteres (espacio incluido)
                        string siguienteCadena = registro.Substring(1, 6);  // "PROG  " (6 caracteres después de H)
                        siguienteCadena = siguienteCadena.Replace("_", "");

                        string verifica_seccion = BuscarSeccion(siguienteCadena);
                        //string verifica_simbolo = BuscarSimbolo(registro);
                        if (verifica_seccion != null)
                        {
                            // Leer los siguientes 6 caracteres (esto sería "000000")
                            string primerosSeis = registro.Substring(7, 6);  // "000000"

                            // Leer los últimos 6 caracteres (esto sería "00100B")
                            string ultimosSeis = registro.Substring(13, 6);  // "00100B"
                            LONSC = ultimosSeis;

                        }
                        else//si no existe, marca error y cierra
                        {
                            MessageBox.Show("Error; simbolo externo duplicado");
                            Close();
                        }
                    }
                    //REGISTRO T
                    else if (primerCaracter == "T")
                    {
                        // Leer los siguientes 6 caracteres (esto sería "000000")
                        int regi = registro.Length;
                        string primerosSeis = registro.Substring(1, 6);  // "000000"
                        string tam = registro.Substring(7, 2);
                        string registrosT = registro.Substring(9);  // Obtener desde el índice 9 hasta el final de la cadena
                        string localidad = DIRSC + "+" + primerosSeis;
                        localidad = EvaluarExpresionHex(localidad);
                        ingresaregistros(localidad, tam, registrosT);
                    }
                    //REGISTRO M
                    else if (primerCaracter == "M")
                    {

                        string primerosSeis = registro.Substring(1, 6);  // "000000"
                        string mediosbits = registro.Substring(7, 2); // cuantos se modifican
                        string signo = registro.Substring(9, 1); //simbolo
                        string registrosM = registro.Substring(10);  // registro
                        registrosM = registrosM.Replace("_", "");
                        registrosM = registrosM.Trim();

                        string numero = BuscarSeccion(registrosM);
                        if (numero == null)
                            numero = BuscarSimbolo(registrosM);
                        if (numero != null)
                        {
                            string localidad = DIRSC + "+" + primerosSeis;//obtiene la direccion a cargar
                            localidad = EvaluarExpresionHex(localidad);
                            string datos = ObtenerDatosDesdeDireccion(localidad); //obtiene los datos que sumare
                            if (mediosbits == "05")
                            {
                                if (signo == "+")
                                    datos = datos + "+" + numero;
                                if (signo == "-")
                                    datos = datos + "-" + numero;

                                datos = EvaluarExpresionHex(datos);
                                ingresaregistrosM(localidad, "03", datos);
                            }
                            if (mediosbits == "06")
                            {
                                if (signo == "+")
                                    datos = datos + "+" + numero;
                                if (signo == "-")
                                    datos = datos + "-" + numero;

                                datos = EvaluarExpresionHex(datos);
                                ingresaregistrosM(localidad, "03", datos);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Bandera de error activada");
                            Close();
                        }
                    }
                    //REGISTRO E
                    else if (primerCaracter == "E")
                    {
                        string siguienteCadena = "";
                        if (registro.Length >= 7)
                        {
                            // Leer los siguientes 6 caracteres (espacio incluido)
                            siguienteCadena = registro.Substring(1, 6);  // "PROG  " (6 caracteres después de E)
                        }

                        if (siguienteCadena != "")
                        {
                            DIREJ = DIRSC + "+" + siguienteCadena;
                            DIREJ = EvaluarExpresionHex(DIREJ);
                        }
                        DIRSC = DIRSC + "+" + LONSC;
                        DIRSC = EvaluarExpresionHex(DIRSC);
                    }
                }
            }
        }
        private string BuscarSeccion(string buscar)
        {
            foreach (DataGridViewRow row in dataGridView3.Rows)
            {
                if (row.Cells["SECCCONTROL"].Value != null && row.Cells["SECCCONTROL"].Value.ToString().Equals(buscar))
                {
                    return row.Cells["DIRECCION"].Value.ToString();
                }
            }
            return null;
        }
        private string BuscarSimbolo(string buscar)
        {
            foreach (DataGridViewRow row in dataGridView3.Rows)
            {
                if (row.Cells["SIMBOLO"].Value != null && row.Cells["SIMBOLO"].Value.ToString().Equals(buscar))
                {
                    return row.Cells["DIRECCION"].Value.ToString();
                }
            }
            return null;
        }
        public string EvaluarExpresionHex(string expresion)
        {
            try
            {
                // Reemplazar los valores hexadecimales por sus equivalentes decimales
                string expresionDecimal = ReemplazarHexPorDecimal(expresion);

                // Usar DataTable.Compute para evaluar la expresión aritmética
                var resultadoDecimal = new DataTable().Compute(expresionDecimal, null);

                // Convertir el resultado a hexadecimal
                int resultadoEntero = Convert.ToInt32(resultadoDecimal);
                string resultadoHex = resultadoEntero.ToString("X");

                return resultadoHex.PadLeft(6, '0'); ;
            }
            catch (Exception ex)
            {
                // Manejar errores
                Console.WriteLine("Error al evaluar la expresión: " + ex.Message);
                return "FFFFFF";
            }
        }
        private void ingresaregistros(string direccion, string tam, string datos)
        {
            int direccionBase = Convert.ToInt32(direccion, 16) & ~0xF; // Redondear hacia abajo al múltiplo más cercano de 10h
            int tamDecimal = Convert.ToInt32(tam, 16); // Tamaño en decimal
            int indexDatos = 0; // Índice en la cadena de datos
            bool primerDatoColoreado = false; // Bandera para saber si ya se cambió el color del primer dato

            while (indexDatos < datos.Length && tamDecimal > 0)
            {
                // Buscar o agregar fila correspondiente a la dirección base
                string direccionHex = direccionBase.ToString("X6");
                DataGridViewRow fila = null;

                foreach (DataGridViewRow row in dataGridView2.Rows)
                {
                    if (row.Cells["DIRECCION_MEMORIA"].Value?.ToString() == direccionHex)
                    {
                        fila = row;
                        break;
                    }
                }

                // Si no existe, agregar nueva fila
                if (fila == null)
                {
                    int nuevaFilaIndex = dataGridView2.Rows.Add();
                    fila = dataGridView2.Rows[nuevaFilaIndex];
                    fila.Cells["DIRECCION_MEMORIA"].Value = direccionHex;

                    // Inicializar columnas con valores vacíos
                    for (int i = 1; i <= 16; i++) // Columnas de CERO a QUINCE
                    {
                        fila.Cells[i].Value = "  ";
                    }
                }

                // Calcular la columna inicial dentro de la dirección base
                int columnaInicio = Convert.ToInt32(direccion, 16) & 0xF; // Posición dentro de la dirección base
                for (int columnaActual = columnaInicio; columnaActual < 16 && indexDatos < datos.Length && tamDecimal > 0; columnaActual++)
                {
                    // Determinar nombre de la columna (CERO, UNO, DOS, etc.)
                    string nombreColumna = NumeroAColumna(columnaActual);

                    // Agregar los datos a la columna
                    fila.Cells[nombreColumna].Value = datos.Substring(indexDatos, 2);

                    // Cambiar el color solo del primer dato que se agrega
                    if (!primerDatoColoreado)
                    {
                        fila.Cells[nombreColumna].Style.BackColor = Color.LightGreen; // Cambiar color de fondo
                        fila.Cells[nombreColumna].Style.ForeColor = Color.Black; // Cambiar color del texto
                        primerDatoColoreado = true; // Marcar que ya se coloreó el primer dato
                    }

                    indexDatos += 2;
                    tamDecimal--;
                }

                // Avanzar a la siguiente dirección base si es necesario
                if (indexDatos < datos.Length && tamDecimal > 0)
                {
                    direccionBase += 0x10; // Incrementar dirección base en 10h
                    direccion = direccionBase.ToString("X6"); // Actualizar dirección como string
                }
            }
        }
        private string ObtenerDatosDesdeDireccion(string direccion)
        {
            // Convertir la dirección a decimal para trabajar más fácilmente
            int direccionDecimal = Convert.ToInt32(direccion, 16);
            StringBuilder resultado = new StringBuilder();

            // Calcular la dirección base correspondiente al múltiplo de 16 más cercano hacia abajo
            int direccionBase = direccionDecimal & ~0xF; // Ejemplo: 002016 -> 002010

            // Iterar para extraer los datos desde la dirección inicial hasta dos direcciones siguientes
            int indexDireccion = 0;
            while (indexDireccion < 3) // Queremos tres valores consecutivos
            {
                // Calcular la dirección actual
                int direccionActual = direccionDecimal + indexDireccion;
                int direccionBaseActual = direccionActual & ~0xF; // Base del bloque actual
                string direccionBaseHex = direccionBaseActual.ToString("X6");

                // Buscar la fila correspondiente a la dirección base actual
                DataGridViewRow fila = null;
                foreach (DataGridViewRow row in dataGridView2.Rows)
                {
                    if (row.Cells["DIRECCION_MEMORIA"].Value?.ToString() == direccionBaseHex)
                    {
                        fila = row;
                        break;
                    }
                }

                // Si no se encuentra la fila, agregar "??" y continuar con la siguiente dirección
                if (fila == null)
                {
                    resultado.Append("??");
                }
                else
                {
                    // Calcular el índice de columna dentro del bloque
                    int columnaIndex = direccionActual & 0xF; // Posición dentro del bloque
                    string nombreColumna = NumeroAColumna(columnaIndex);

                    // Obtener el valor de la celda y agregarlo al resultado
                    string dato = fila.Cells[nombreColumna].Value?.ToString()?.Trim() ?? "??";
                    resultado.Append(dato);
                }

                indexDireccion++;
            }

            return resultado.ToString();
        }
        private void ingresaregistrosM(string direccion, string tam, string datos)
        {
            int direccionBase = Convert.ToInt32(direccion, 16) & ~0xF; // Redondear hacia abajo al múltiplo más cercano de 10h
            int tamDecimal = Convert.ToInt32(tam, 16); // Tamaño en decimal
            int indexDatos = 0; // Índice en la cadena de datos
            bool primerDatoColoreado = false; // Bandera para saber si ya se cambió el color del primer dato

            while (indexDatos < datos.Length && tamDecimal > 0)
            {
                // Buscar o agregar fila correspondiente a la dirección base
                string direccionHex = direccionBase.ToString("X6");
                DataGridViewRow fila = null;

                foreach (DataGridViewRow row in dataGridView2.Rows)
                {
                    if (row.Cells["DIRECCION_MEMORIA"].Value?.ToString() == direccionHex)
                    {
                        fila = row;
                        break;
                    }
                }

                // Si no existe, agregar nueva fila
                if (fila == null)
                {
                    int nuevaFilaIndex = dataGridView2.Rows.Add();
                    fila = dataGridView2.Rows[nuevaFilaIndex];
                    fila.Cells["DIRECCION_MEMORIA"].Value = direccionHex;

                    // Inicializar columnas con valores vacíos
                    for (int i = 1; i <= 16; i++) // Columnas de CERO a QUINCE
                    {
                        fila.Cells[i].Value = "  ";
                    }
                }

                // Calcular la columna inicial dentro de la dirección base
                int columnaInicio = Convert.ToInt32(direccion, 16) & 0xF; // Posición dentro de la dirección base
                for (int columnaActual = columnaInicio; columnaActual < 16 && indexDatos < datos.Length && tamDecimal > 0; columnaActual++)
                {
                    // Determinar nombre de la columna (CERO, UNO, DOS, etc.)
                    string nombreColumna = NumeroAColumna(columnaActual);

                    // Agregar los datos a la columna
                    fila.Cells[nombreColumna].Value = datos.Substring(indexDatos, 2);

                    // Cambiar el color solo del primer dato que se agrega
                    if (!primerDatoColoreado)
                    {
                        fila.Cells[nombreColumna].Style.BackColor = Color.LightPink; // Cambiar color de fondo
                        fila.Cells[nombreColumna].Style.ForeColor = Color.Black; // Cambiar color del texto
                                                                                 // primerDatoColoreado = true; // Marcar que ya se coloreó el primer dato
                    }

                    indexDatos += 2;
                    tamDecimal--;
                }

                // Avanzar a la siguiente dirección base si es necesario
                if (indexDatos < datos.Length && tamDecimal > 0)
                {
                    direccionBase += 0x10; // Incrementar dirección base en 10h
                    direccion = direccionBase.ToString("X6"); // Actualizar dirección como string
                }
            }
        }
        private string ReemplazarHexPorDecimal(string expresion)
        {
            // Usamos una expresión regular para encontrar los valores hexadecimales
            var regex = new System.Text.RegularExpressions.Regex(@"\b[0-9A-Fa-f]{6}\b");
            return regex.Replace(expresion, match =>
            {
                // Convertir cada valor hexadecimal a su equivalente decimal
                string valorHex = match.Value;
                int valorDecimal = Convert.ToInt32(valorHex, 16);
                return valorDecimal.ToString();
            });
        }
        private string NumeroAColumna(int numero)
        {
            string[] columnas = { "CERO", "UNO", "DOS", "TRES", "CUATRO", "CINCO", "SEIS", "SIETE",
                          "OCHO", "NUEVE", "DIEZ", "ONCE", "DOCE", "TRECE", "CATORCE", "QUINCE" };
            return columnas[numero];
        }
    }
}
