using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Antlr4.Runtime;
using Antlr4.Runtime.Tree;
using System;
using System.Text.RegularExpressions;
using System.Security.Cryptography;

namespace Practica03
{
    public class paso2
    {
        private Form1 form; // Referencia al formulario
        public string BASECODOB = "FF1";
        public string rsubcode = "4F0000";
        public bool huboerrorTABSIM = false;
        public bool huboerrorFR = false;
        public bool huboerrorNR = false;
        public bool huboerrorMDNE = false;
        public bool huboerrorEI = false;
        public string ControlSeccion;
        // Constructor que recibe el formulario
        public paso2(Form1 form)
        {
            this.form = form;
        }
        // Método para realizar las operaciones
        public void Ejecutar()
        {
            // Recorrer todas las filas del DataGridView1
            foreach (DataGridViewRow row in form.dataGridView1.Rows)
            {
                huboerrorTABSIM = false;
                huboerrorFR = false;
                huboerrorNR = false;
                huboerrorMDNE = false;
                huboerrorEI = false;
                string formato = row.Cells["FORMATO"].Value?.ToString();
                string instruccion = row.Cells["INSTRUCCION"].Value?.ToString();
                string operando = row.Cells["OPERANDO"].Value?.ToString();
                string error = row.Cells["MODO_O_ERROR"].Value?.ToString();
                string etiqueta = row.Cells["ETIQUETA"].Value?.ToString();
                string cpSiguiente = ObtenerCPSiguiente(row.Index); // Método auxiliar para obtener CP de la siguiente línea
                if (instruccion == "START")
                    ControlSeccion = ObtenerBloqueInicio(etiqueta);
                else
                    if (instruccion == "CSECT")
                    ControlSeccion = ObtenerBloqueInicio(etiqueta);
                if (error != form.error1 && error != form.error3)
                {
                    if (formato == "formato1")
                    {
                        // Procesar formato 1
                        string codigoobjeto = returnCODOB1(instruccion);
                        row.Cells["CODOB"].Value = codigoobjeto;
                        row.Cells["ERRORESCODOB"].Value = form.codetext1;
                    }
                    else if (formato == "formato2" && instruccion != "SHIFTL" && instruccion != "SHIFTR")
                    {


                        string codigoobjeto = returnCODOB2(instruccion, operando);
                        row.Cells["CODOB"].Value = codigoobjeto;
                        row.Cells["ERRORESCODOB"].Value = form.codetext1;

                        // Procesar formato 2

                    }
                    else if (formato == "formato3")
                    {
                        // Procesar formato 3
                        if (instruccion == "RSUB")
                        {
                            row.Cells["CODOB"].Value = rsubcode;
                            row.Cells["ERRORESCODOB"].Value = form.codetext1;
                        }
                        else
                        {
                            string codigoobjeto = returnCODOB3(instruccion, operando, cpSiguiente, row);
                            row.Cells["CODOB"].Value = codigoobjeto;
                            if (huboerrorEI)
                            {
                                row.Cells["ERRORESCODOB"].Value = "Error: expresión invalida";
                            }
                            else if (huboerrorTABSIM)
                            {
                                row.Cells["ERRORESCODOB"].Value = form.errorobjeto1;

                            }
                            else if (huboerrorFR)
                            {
                                row.Cells["ERRORESCODOB"].Value = form.errorobjeto2;
                            }
                            else if (huboerrorMDNE)
                            {
                                row.Cells["ERRORESCODOB"].Value = form.errorobjeto3;
                            }
                            else if (huboerrorNR)
                            {
                                row.Cells["ERRORESCODOB"].Value = form.errorobjeto4;
                            }
                            else
                            {
                                row.Cells["ERRORESCODOB"].Value = form.codetext1;
                            }
                        }
                    }
                    else if (formato == "formato4")
                    {
                        // Procesar formato 4
                        if (instruccion == "+RSUB")
                        {
                            row.Cells["CODOB"].Value = rsubcode + "00";
                            row.Cells["ERRORESCODOB"].Value = form.codetext1;
                        }
                        else
                        {
                            string codigoobjeto = returnCODOB4(instruccion, operando, cpSiguiente);
                            row.Cells["CODOB"].Value = codigoobjeto;
                            if (huboerrorTABSIM)
                            {
                                row.Cells["ERRORESCODOB"].Value = form.errorobjeto1;

                            }
                            else if (huboerrorMDNE)
                            {
                                row.Cells["ERRORESCODOB"].Value = form.errorobjeto3;
                            }
                            else if (huboerrorEI)
                            {
                                row.Cells["ERRORESCODOB"].Value = "Error: expresión invalida";
                            }
                            else if (huboerrorFR)
                            {
                                row.Cells["ERRORESCODOB"].Value = form.errorobjeto2;
                            }
                            else
                            {
                                row.Cells["ERRORESCODOB"].Value = form.codetext1;
                            }
                        }

                    }
                    else if (instruccion == "SHIFTL" || instruccion == "SHIFTR")
                    {

                        string codeS = ReturnCode2(instruccion);
                        string[] elementos = operando.Split(',');

                        if (elementos.Length == 2)
                        {
                            string elemento1 = elementos[0].Trim();
                            string elemento2 = "9";
                            string registross = regresaregistros(elemento1);
                            row.Cells["CODOB"].Value = codeS + registross + elemento2;
                            row.Cells["ERRORESCODOB"].Value = form.codetext1;
                        }

                    }
                    else if (instruccion == "BYTE")
                    {
                        // Procesar BYTE
                        string codigoobjeto = ProcesarBYTE(operando);
                        row.Cells["CODOB"].Value = codigoobjeto;
                        row.Cells["ERRORESCODOB"].Value = form.codetext1;
                    }
                    else if (instruccion == "WORD")
                    {
                        // Procesar WORD
                        string codigoobjeto = ProcesarWORD(operando);
                        if(codigoobjeto == "Error: expresión inválida")
                        {
                            row.Cells["CODOB"].Value = "FFFFFF";
                            row.Cells["ERRORESCODOB"].Value = codigoobjeto;
                        }
                        else
                        {
                            row.Cells["CODOB"].Value = codigoobjeto;
                            row.Cells["ERRORESCODOB"].Value = form.codetext1;
                        }
                    }
                    else if (instruccion == "BASE")
                    {
                        // Procesar BASE (puede ser solo configuración)
                        string codigoobjeto = ProcesarBASE(operando);
                        row.Cells["CODOB"].Value = form.codetext1;
                        row.Cells["ERRORESCODOB"].Value = form.codetext1;
                    }
                    else if (instruccion == "START")
                    {
                        row.Cells["CODOB"].Value = form.codetext1;
                        row.Cells["ERRORESCODOB"].Value = form.codetext1;
                    }
                    else if (instruccion == "END")
                    {
                        row.Cells["CODOB"].Value = form.codetext1;
                        row.Cells["ERRORESCODOB"].Value = form.codetext1;
                    }
                    else if (instruccion == "RESW")
                    {
                        row.Cells["CODOB"].Value = form.codetext1;
                        row.Cells["ERRORESCODOB"].Value = form.codetext1;
                    }
                    else
                    {
                        row.Cells["CODOB"].Value = form.codetext1;
                        row.Cells["ERRORESCODOB"].Value = form.codetext1;
                    }
                }
                else
                {
                    row.Cells["CODOB"].Value = form.codetext1;
                    row.Cells["ERRORESCODOB"].Value = form.codetext1;
                }
            }

        }
        //REGRESA VALOR DE REGISTRO
        string regresaregistros(string tipo)
        {
            string registro;
            switch (tipo)
            {
                case "A":
                    registro = "0";
                    break;
                case "X":
                    registro = "1";
                    break;
                case "L":
                    registro = "2";
                    break;
                case "B":
                    registro = "3";
                    break;
                case "S":
                    registro = "4";
                    break;
                case "T":
                    registro = "5";
                    break;
                case "F":
                    registro = "6";
                    break;
                case "CP":
                    registro = "8";
                    break;
                case "SW":
                    registro = "9";
                    break;
                default:
                    registro = "error";
                    break;

            }
            return registro;
        }


        // Método auxiliar para obtener el CP de la siguiente línea
        private string ObtenerCPSiguiente(int rowIndex)
        {
            if (rowIndex < form.dataGridView1.Rows.Count - 1)
            {
                int currentBlock = GetNumBloqueInstruccion(form.dataGridView1.Rows[rowIndex]);

                // Buscar la siguiente instrucción en el mismo bloque
                for (int i = rowIndex + 1; i < form.dataGridView1.Rows.Count; i++)
                {
                    var nextRow = form.dataGridView1.Rows[i];
                    int nextBlock = GetNumBloqueInstruccion(nextRow);

                    if (nextBlock == currentBlock)
                    {
                        return nextRow.Cells["CP"].Value?.ToString();
                    }
                    else if (nextBlock > currentBlock)
                    {
                        continue; // Pasamos a otro bloque
                    }
                }
            }
            return null;
        }

        // Implementación de las nuevas funciones returnCODOB1, 2, 3 y 4
        public string returnCODOB1(string instruccion)
        {

            string dato = ReturnCode1(instruccion);
            return dato;
        }
        
        public string returnCODOB2(string instruccion, string operando)
        {
            // Obtener el código de la instrucción
            string codigo = ReturnCode2(instruccion);
            string registroscodes;

            // Inicializar variables para los dos operandos
            string parte1 = "";
            string parte2 = "";
            bool parte1EsNumero = false;
            bool parte2EsNumero = false;

            // Verificar si el operando contiene una coma
            if (!string.IsNullOrEmpty(operando) && operando.Contains(","))
            {
                // Separar el operando por la coma
                string[] partes = operando.Split(',');

                // Asignar las partes
                if (partes.Length == 2)
                {
                    parte1 = partes[0].Trim(); // Primera parte del operando
                    parte2 = partes[1].Trim(); // Segunda parte del operando

                    // Verificar si cada parte es un número
                    parte1EsNumero = int.TryParse(parte1, out _);
                    parte2EsNumero = int.TryParse(parte2, out _);
                }
            }
            else
            {
                // Si solo hay una parte en el operando, la segunda parte será 0
                parte1 = operando.Trim();
                parte2 = "0"; // Completar con un 0
            }

            // Validar si parte1 es un solo carácter
            if (parte1.Length == 1 && !parte1EsNumero && parte2.Equals("0"))
            {
                // Si el operando es una sola letra, agregar 0 para completar los dos bytes
                registroscodes = regresaregistros(parte1) + "0";
            }
            else if (parte2EsNumero)
            {
                // Si la parte 2 es un número, concatenar el código del registro con la parte 2
                registroscodes = regresaregistros(parte1) + parte2;
            }
            else
            {
                // Caso general para cuando parte1 y parte2 no son números
                registroscodes = regresaregistros(parte1) + regresaregistros(parte2);
            }

            // Devolver el código final concatenado
            return codigo + registroscodes;
        }


        public string returnCODOB3(string instruccion, string operando, string cpSiguiente, DataGridViewRow rowActual)
        {
            // Paso 1: Obtener el código de la instrucción y convertir a binario
            string coditHex = ReturnCode3(instruccion);  // Obtiene código en hexadecimal, por ejemplo "2C"
            string coditBin = HexToBin(coditHex);        // Convierte a binario "00101100"
            string coditRecortado = coditBin.Substring(0, 6); // Toma los primeros 6 bits "001011"

            // Paso 2: Determinar las banderas n e i
            string ni = banderas(operando[0].ToString());  // Verifica si el primer carácter es @, # o ninguno
            if (operando.Contains("#"))
            {
                operando=operando.Replace("#","");
            }
            if (operando.Contains("@"))
            {
                operando = operando.Replace("@", "");
            }
            string numero = operando.Replace(",X", "").Trim();
            // Paso 3: Procesar el operando para determinar la bandera x
            string x = "0";  // Inicialmente asumimos que la bandera x es "0"
            string b = "0";  // Inicialmente b es "0"
            string p = "0";  // Inicialmente p es "0"
            string e = "0";  // Siempre e es "0"
            string desp = ""; // Desplazamiento de 3 dígitos
            string dir = "";
            string tipo = "";
            string nobloque = "";
            string se = "";
            int numBloqueActual = GetNumBloqueInstruccion(rowActual);
            int dirBaseBloqueActual = GetDireccionInicialBloque(numBloqueActual);
            // Verificar si el operando contiene una etiqueta o número
            if (EsExpresion(operando))
            {
                var (valido, terminosR, simbolosExternos) = DeterminarTipoExpresion(operando);
                if (valido == "Error")
                {
                    b = "1";
                    p = "1";
                    desp = "FFF";
                    huboerrorEI = true;
                }
                else
                {
                    operando = EvaluarEQU(operando, valido).Resultado;
                    if (operando == "Error")
                    {
                        b = "1";
                        p = "1";
                        desp = "FFF";
                        huboerrorEI = true;
                    }
                    else
                    {
                        operando = operando.PadLeft(3, '0');
                        if(operando.Length > 3)
                        {
                            operando = operando.Substring(operando.Length - 3);
                        }
                        desp = operando;
                        int operandoDecimal = Convert.ToInt32(operando, 16);
                        operando = operandoDecimal.ToString();
                        operando.Trim();

                    }
                }
            }
            if (IsString(operando)) //si el operando es una etiqueta
            {
                if (operando.Contains(",X"))
                {
                    x = "1";
                }
                else
                {
                    x = "0";
                }
                
                // Paso 4: Buscar la etiqueta en el DataGridView2
                string etiqueta = operando.Replace(",X", "").Trim(); // Quitar el ",X" y obtener la etiqueta

                bool found = false;
                foreach (DataGridViewRow row in form.dataGridView2.Rows) // Iterar en las filas del DataGridView2
                {
                    if (row.Cells["DIRECCION"].Value != null && row.Cells["DIRECCION"].Value.ToString() == etiqueta && row.Cells["CONTROLSE"].Value.ToString() == ControlSeccion)
                    {
                        dir = row.Cells["DIRECCION_TAMBSIM"].Value.ToString(); // Obtener la dirección asociada
                        nobloque = row.Cells["NUMBLOQUE"].Value.ToString();
                        tipo = row.Cells["TIPO"].Value.ToString();
                        se = row.Cells["SE"].Value.ToString();
                        found = true;

                        break;
                    }
                }
                if (tipo == "A")
                {
                    desp = dir.Length > 3 ? dir.Substring(dir.Length - 3) : dir.PadLeft(3, '0');
                }
                else
                {
                    if (found && se == "No")
                    {
                        // Caso: Se encontró la etiqueta, calcular desp = dir - cpSiguiente
                        int numBloqueEtiqueta = Convert.ToInt32(nobloque, 16);
                        int dirBaseBloqueEtiqueta = GetDireccionInicialBloque(numBloqueEtiqueta);

                        int dirDecimal = Convert.ToInt32(dir, 16) + dirBaseBloqueEtiqueta;
                        int cpSigDecimal = Convert.ToInt32(cpSiguiente, 16) + dirBaseBloqueActual;
                        int diferencia = dirDecimal - cpSigDecimal;

                        if (diferencia >= -2048 && diferencia <= 2047)  // Rango de -2048 a 2047
                        {
                            // Caso 1: Bandera p = 1, b = 0
                            b = "0";
                            p = "1";
                            desp = diferencia.ToString("X");  // Convertir a hexadecimal y rellenar
                            desp = desp.Length > 3 ? desp.Substring(desp.Length - 3) : desp.PadLeft(3, '0');
                        }
                        else
                        {
                            // Caso: Desplazamiento fuera del rango, usar BASECODOB
                            int baseDecimal = Convert.ToInt32(BASECODOB, 16); // Convertir BASECODOB a decimal
                            diferencia = dirDecimal - baseDecimal;

                            if (diferencia >= 0 && diferencia <= 4095)  // Rango de 000 a FFF
                            {
                                // Caso 2: Bandera p = 0, b = 1
                                b = "1";
                                p = "0";
                                desp = diferencia.ToString("X");  // Convertir a hexadecimal y rellenar
                                desp = desp.Length > 3 ? desp.Substring(desp.Length - 3) : desp.PadLeft(3, '0');
                            }
                            else
                            {
                                // Caso 3: Fuera de los rangos, bandera b = 1, p = 1 y desp = FFF
                                b = "1";
                                p = "1";
                                desp = "FFF";
                                huboerrorNR = true;
                            }
                        }
                    }
                    else if (found && se == "Si")
                    {
                        b = "0";
                        p = "0";
                        desp = "000";
                    }
                    else
                    {
                        // Caso: No se encontró la etiqueta, bandera b = 1, p = 1, desp = FFF
                        b = "1";
                        p = "1";
                        desp = "FFF";
                        huboerrorTABSIM = true;
                    }
                }
            }
            else if (IsNumeric(numero) && !operando.Contains(",X"))
            {
                x = "0";  // Si el operando es un número decimal o hexadecimal

                // Paso 4: Calcular el desplazamiento 'desp'
                if (operando.EndsWith("H"))  // Si el operando es hexadecimal
                {
                    desp = operando.TrimEnd('H').PadLeft(3, '0');  // Asegurar que tenga 3 caracteres hexadecimales
                }
                else  // Si el operando es decimal
                {
                    int operandoDecimal = int.Parse(operando);
                    desp = operandoDecimal.ToString("X").PadLeft(3, '0');  // Convertir a hexadecimal y asegurar 3 dígitos
                }

                // Las banderas b y p ya son "0", no hay necesidad de cambiar
            }
            else if (IsNumeric(operando) && operando.Contains(",X"))
            {
                if (operando.Contains(",X"))
                {
                    operando = operando.Replace(",X", "");
                }
                x = "1";  // Si es un número acompañado de ,X
                if (operando.EndsWith("H"))  // Si el operando es hexadecimal
                {
                    desp = operando.TrimEnd('H').PadLeft(3, '0');  // Asegurar que tenga 3 caracteres hexadecimales
                }
                else  // Si el operando es decimal
                {
                    int operandoDecimal = int.Parse(operando);
                    desp = operandoDecimal.ToString("X").PadLeft(3, '0');  // Convertir a hexadecimal y asegurar 3 dígitos
                }
            }
            else if (IsString(operando) && operando.Contains(",X"))
            {
                x = "1";  // Si es una etiqueta acompañada de ,X

                // Paso 4: Buscar la etiqueta en el DataGridView2
                string etiqueta = operando.Replace(",X", "").Trim(); // Quitar el ",X" y obtener la etiqueta

                bool found = false;
                foreach (DataGridViewRow row in form.dataGridView2.Rows) // Iterar en las filas del DataGridView2
                {
                    if (row.Cells["DIRECCION"].Value != null && row.Cells["DIRECCION"].Value.ToString() == etiqueta)
                    {
                        dir = row.Cells["DIRECCION_TAMBSIM"].Value.ToString(); // Obtener la dirección asociada
                        nobloque = row.Cells["NUMBLOQUE"].Value.ToString();
                        found = true;
                        break;
                    }
                }

                if (found)
                {
                    // Caso: Se encontró la etiqueta, calcular desp = dir - cpSiguiente
                    int numBloqueEtiqueta = Convert.ToInt32(nobloque, 16);
                    int dirBaseBloqueEtiqueta = GetDireccionInicialBloque(numBloqueEtiqueta);

                    int dirDecimal = Convert.ToInt32(dir, 16) + dirBaseBloqueEtiqueta;
                    int cpSigDecimal = Convert.ToInt32(cpSiguiente, 16) + dirBaseBloqueActual;
                    int diferencia = dirDecimal - cpSigDecimal;

                    if (diferencia >= -2048 && diferencia <= 2047)  // Rango de -2048 a 2047
                    {

                        // Caso 1: Bandera p = 1, b = 0
                        b = "0";
                        p = "1";
                        desp = diferencia.ToString("X").PadLeft(3, '0');  // Convertir a hexadecimal y rellenar
                    }
                    else
                    {
                        // Caso: Desplazamiento fuera del rango, usar BASECODOB
                        int baseDecimal = Convert.ToInt32(BASECODOB, 16); // Convertir BASECODOB a decimal
                        diferencia = dirDecimal - baseDecimal;

                        if (diferencia >= 0 && diferencia <= 4095)  // Rango de 000 a FFF
                        {
                            // Caso 2: Bandera p = 0, b = 1
                            b = "1";
                            p = "0";
                            desp = diferencia.ToString("X").PadLeft(3, '0');  // Convertir a hexadecimal y rellenar
                        }
                        else
                        {
                            // Caso 3: Fuera de los rangos, bandera b = 1, p = 1 y desp = FFF
                            b = "1";
                            p = "1";
                            desp = "FFF";
                            huboerrorNR = true;
                        }
                    }
                }
                else
                {
                    // Caso: No se encontró la etiqueta, bandera b = 1, p = 1, desp = FFF
                    b = "1";
                    p = "1";
                    desp = "FFF";
                    huboerrorTABSIM = true;
                }
            }

            // Paso 5: Concatenar los bits de la instrucción, las banderas ni, x, b, p, e y desp
            string resultadoBinario = coditRecortado + ni + x + b + p + e;

            // Convertir el resultado binario a hexadecimal asegurando que tenga 3 caracteres
            string resultadoHex = BinToHex(resultadoBinario).PadLeft(3, '0');

            // Concatenar el desplazamiento (desp) a la instrucción codificada
            resultadoHex += desp;
            
            // Devolver el código final, asegurando que el resultado tiene exactamente 6 caracteres
            return resultadoHex.PadLeft(6, '0');

        }

        // Función para convertir un valor hexadecimal a binario
        string HexToBin(string hex)
        {
            return Convert.ToString(Convert.ToInt32(hex, 16), 2).PadLeft(8, '0');
        }

        // Función para convertir un valor binario a hexadecimal
        string BinToHex(string bin)
        {
            return Convert.ToInt32(bin, 2).ToString("X").PadLeft(2, '0');
        }

        // Función para verificar si el operando es una cadena
        bool IsString(string operando)
        {
            return !IsNumeric(operando) && !operando.Contains("#") && !operando.Contains("@");
        }

        // Función para verificar si el operando es un número (en decimal o hexadecimal)
        bool IsNumeric(string operando)
        {
            if (operando.Contains(",X"))
            {
                operando = operando.Replace(",X", "");
            }
            if(int.TryParse(operando, out _))
            {
                return true;
            }
            return int.TryParse(operando, out _) || (operando.EndsWith("H") && int.TryParse(operando.TrimEnd('H'), System.Globalization.NumberStyles.HexNumber, null, out _));
        }

        // Función que devuelve la bandera n-i
        string banderas(string tipo)
        {
            switch (tipo)
            {
                case "#":
                    return "01";  // n = 0, i = 1
                case "@":
                    return "10";  // n = 1, i = 0
                default:
                    return "11";  // n = 1, i = 1 (sin @ o #)
            }
        }
        string HexToBin2(string hex)
        {
            try
            {
                // Validar que la cadena solo contenga caracteres hexadecimales
                hex = hex.Trim();  // Eliminar espacios en blanco al inicio y al final

                // Asegurarse de que todos los caracteres sean válidos
                if (!System.Text.RegularExpressions.Regex.IsMatch(hex, @"\A\b[0-9a-fA-F]+\b\Z"))
                {
                    throw new FormatException("La cadena contiene caracteres no hexadecimales.");
                }

                // Convertir de hexadecimal a binario
                return Convert.ToString(Convert.ToInt32(hex, 16), 2).PadLeft(8, '0');
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Error al convertir de hexadecimal a binario: " + ex.Message);
                return string.Empty;  // Retorna una cadena vacía en caso de error
            }
        }

        //paso 4 ************///////////////
        public string returnCODOB4(string instruccion, string operando, string cpSiguiente)
        {
            if (instruccion.Contains("+"))
            {
                instruccion = instruccion.Replace("+", "");
            }
            // Paso 1: Obtener el código de la instrucción y convertir a binario
            string coditHex = ReturnCode3(instruccion);  // Obtiene código en hexadecimal
            string coditBin = HexToBin2(coditHex);       // Convierte a binario
            string coditRecortado = coditBin.Length >= 6 ? coditBin.Substring(0, 6) : string.Empty; // Toma los primeros 6 bits


            // Paso 2: Determinar las banderas n e i
            string ni = banderas(operando[0].ToString());  // Verifica si el primer carácter es @, # o ninguno
            if (operando.Contains("#"))
            {
                operando = operando.Replace("#", "");
            }
            if (operando.Contains("@"))
            {
                operando = operando.Replace("@", "");
            }

            // Paso 3: Inicialización de banderas y dirección
            string x = "0";  // Bandera x inicialmente "0"
            string b = "0";  // Bandera b siempre "0"
            string p = "0";  // Bandera p siempre "0"
            string e = "1";  // Bandera e siempre "1" en formato 4
            string dir = ""; // Dirección de 5 dígitos hexadecimales
            string nobloque = "";
            string tipo = "";
            string se = "";

            // Paso 4: Verificar si el operando tiene una etiqueta con o sin ,X
            bool tieneX = operando.Contains(",X");  // Verifica si el operando contiene ",X"
            if(tieneX == true)
            {
                operando = operando.Replace(",X", "").Trim();
            }
            string etiqueta = operando.Replace(",X", "").Trim(); // Quitar el ",X" y obtener la etiqueta
            if (EsExpresion(operando))
            {
                var (valido, terminosR, simbolosExternos) = DeterminarTipoExpresion(operando);
                if (valido == "Error")
                {
                    b = "1";
                    p = "1";
                    dir = "FFFFF";
                    huboerrorEI = true;
                }
                else
                {
                    operando = EvaluarEQU(operando, valido).Resultado;
                    if (operando == "Error")
                    {
                        b = "1";
                        p = "1";
                        dir = "FFFFF";
                        huboerrorEI = true;
                    }
                    else
                    {
                        operando = operando.PadLeft(5, '0');
                        if (operando.Length > 5)
                        {
                            operando = operando.Substring(operando.Length - 5);
                        }
                        if(simbolosExternos != 0)
                        {
                            operando += "*SE";
                        }
                        dir = operando;
                        if (operando.Contains("*"))
                        {
                            operando = operando.Replace("*SE", "");
                        }
                        int operandoDecimal = Convert.ToInt32(operando, 16);
                        operando = operandoDecimal.ToString();
                        operando.Trim();
                    }
                }
            }
            else
            {
                // Buscar la dirección de la etiqueta en DataGridView2
                bool found = false;
                foreach (DataGridViewRow row in form.dataGridView2.Rows)
                {
                    // Comparar con la columna que contiene la etiqueta. Suponiendo que sea "ETIQUETA", puedes cambiar si es otra
                    if (row.Cells["DIRECCION"].Value != null && row.Cells["DIRECCION"].Value.ToString() == etiqueta && row.Cells["CONTROLSE"].Value.ToString() == ControlSeccion)
                    {
                        dir = row.Cells["DIRECCION_TAMBSIM"].Value?.ToString(); // Obtener la dirección asociada
                        nobloque = row.Cells["NUMBLOQUE"].Value?.ToString();
                        tipo = row.Cells["TIPO"].Value?.ToString();
                        se = row.Cells["SE"].Value?.ToString();
                        found = true;
                        break;
                    }
                }

                if (tipo == "A")
                {
                    int valor = Convert.ToInt32(dir, 16);
                    if (valor < 4096)
                    {
                        b = "1";
                        p = "1";
                        dir = "FFFFF";
                        huboerrorFR = true;
                    }
                }
                else
                {
                    // Validar si se encontró una dirección y si es válida
                    if (found && !string.IsNullOrEmpty(dir) && se == "No")
                    {
                        if (tipo == "R")
                        {
                            int numBloqueDir = Convert.ToInt32(nobloque, 16);
                            int direccion = Convert.ToInt32(dir, 16) + GetDireccionInicialBloque(numBloqueDir);
                            dir = direccion.ToString("X");
                        }
                        // Asegurarse de que la dirección encontrada tenga exactamente 5 caracteres hexadecimales
                        dir = dir.Remove(0, 1);
                    }
                    else if (found && se == "Si")
                    {
                        b = "0";
                        p = "0";
                        dir = "00000";
                    }
                    else
                    {
                        // Si no se encontró la etiqueta o la dirección no es válida, asignar "FFFFF"
                        b = "1";
                        p = "1";
                        dir = "FFFFF";
                        huboerrorTABSIM = true;
                    }
                }
            }

            // Paso 5: Si el operando tiene ",X", la bandera x será "1"
            if (tieneX == true)
            {
                x = "1";
            }
            if (dir.Contains("*"))
            {
                string resultadoBi = coditRecortado + ni + x + b + p + e;

                // Convertir el resultado binario a hexadecimal y asegurar que tenga 3 caracteres
                string resultadoHe = BinToHex(resultadoBi).PadLeft(3, '0');

                // Concatenar la dirección (dir) a la instrucción codificada
                resultadoHe += dir;

                // Agregar un asterisco al final
                if (tipo != "A" && huboerrorEI == false && se == "No")
                {
                    resultadoHe += "*R";
                }
                else if (huboerrorEI == false && se == "Si")
                {
                    resultadoHe += "*SE";
                }



                // Devolver el código final, asegurando que el resultado tiene exactamente 8 caracteres más el asterisco
                return resultadoHe.PadLeft(8, '0');
            }
            dir = dir.Length > 5 ? dir.Substring(dir.Length - 5) : dir.PadLeft(5, '0');
            // Paso 6: Concatenar los bits de la instrucción, las banderas ni, x, b, p, e y dir
            string resultadoBinario = coditRecortado + ni + x + b + p + e;

            // Convertir el resultado binario a hexadecimal y asegurar que tenga 3 caracteres
            string resultadoHex = BinToHex(resultadoBinario).PadLeft(3, '0');

            // Concatenar la dirección (dir) a la instrucción codificada
            resultadoHex += dir;

            // Agregar un asterisco al final
            if (tipo != "A" && huboerrorEI == false && se == "No")
            {
                resultadoHex += "*R";
            }
            else if (huboerrorEI == false && se == "Si")
            {
                resultadoHex += "*SE";
            }


            
            // Devolver el código final, asegurando que el resultado tiene exactamente 8 caracteres más el asterisco
            return resultadoHex.PadLeft(8, '0');
        }


        // Funciones para BYTE, WORD y BASE
        public string ProcesarBYTE(string operando)
        {
            string codigo = "";

            if (operando.StartsWith("C'") && operando.EndsWith("'"))
            {
                // Procesar cadena de texto y convertirla a ASCII
                string cadena = operando.Substring(2, operando.Length - 3);
                foreach (char c in cadena)
                {
                    codigo += ((int)c).ToString("X2"); // Convertir cada carácter a su valor ASCII en hexadecimal
                }
            }
            else if (operando.StartsWith("X'") && operando.EndsWith("'"))
            {
                // Procesar número hexadecimal
                string hex = operando.Substring(2, operando.Length - 3);
                if (hex.Length % 2 != 0)
                {
                    hex = "0" + hex; // Completar con 0 si el número es impar
                }
                codigo = hex;
            }

            return codigo;
        }


        public string ProcesarWORD(string operando)
        {
            string codigo = "";
            string valido = "";

            if (operando.EndsWith("H"))
            {
                // Es un número hexadecimal
                string hex = operando.TrimEnd('H');
                codigo = int.Parse(hex, System.Globalization.NumberStyles.HexNumber).ToString("X6"); // Completar a 6 caracteres (3 bytes)
            }
            else if (int.TryParse(operando, out int valorDecimal))
            {
                // Es un número decimal
                codigo = valorDecimal.ToString("X6"); // Convertir a hexadecimal y completar a 6 caracteres
            }
            else
            {
                // Es una expresión (puede contener símbolos)
                var (resultado, terminosR, simbolosExternos) = EvaluarEQU(operando, valido);
                if (resultado == "Error")
                {
                    codigo = "Error: expresión inválida";
                }
                else
                {
                    // Primero aplicar padding al resultado numérico
                    codigo = resultado.PadLeft(6, '0');

                    // Si excede los 6 caracteres, truncar desde la derecha
                    if (codigo.Length > 6)
                    {
                        codigo = codigo.Substring(codigo.Length - 6);
                    }

                    // Luego agregar los marcadores *R y *SE
                    for (int i = 0; i < terminosR; i++)
                    {
                        codigo += "*R";
                    }
                    for (int i = 0; i < simbolosExternos; i++)
                    {
                        codigo += "*SE";
                    }
                }
            }

            return codigo;
        }


        public string ProcesarBASE(string operando)
        {

            // Implementar la lógica para procesar BASE
            foreach (DataGridViewRow row in form.dataGridView2.Rows)
            {
                string simbolo = row.Cells["DIRECCION"].Value?.ToString();
                string dir = row.Cells["DIRECCION_TAMBSIM"].Value?.ToString();
                if (simbolo == operando)
                {
                    BASECODOB = dir;
                    return BASECODOB;
                }
                else
                {
                    BASECODOB = "error";
                }
            }
            return BASECODOB;
        }
        public string ReturnCode1(string data)
        {
            string code = "00";
            switch (data)
            {
                case "FIX":
                    code = "C4";
                    break;
                case "FLOAT":
                    code = "C0";
                    break;
                case "HIO":
                    code = "F4";
                    break;
                case "NORM":
                    code = "C8";
                    break;
                case "SIO":
                    code = "F0";
                    break;
                case "TIO":
                    code = "F8";
                    break;
                default:
                    code = "error";
                    break;
            }
            return code;
        }//codigo objeto formato1
        public string ReturnCode2(string data)
        {
            string code = "00";
            switch (data)
            {
                case "RMO":
                    code = "AC";
                    break;
                case "SHIFTL":
                    code = "A4";
                    break;
                case "SHIFTR":
                    code = "A8";
                    break;
                case "SUBR":
                    code = "94";
                    break;
                case "SVC":
                    code = "B0";
                    break;
                case "TIXR":
                    code = "B8";
                    break;
                case "ADDR":
                    code = "90";
                    break;
                case "CLEAR":
                    code = "B4";
                    break;
                case "COMPR":
                    code = "A0";
                    break;
                case "DIVR":
                    code = "9C";
                    break;
                case "MULR":
                    code = "98";
                    break;
                default:
                    code = "error";
                    break;
            }
            return code;
        }//codigo objeto formato 2
        public string ReturnCode3(string data)
        {
            string code = "00";
            switch (data)
            {
                case "RD":
                    code = "D8";
                    break;
                case "RSUB":
                    code = "4C";
                    break;
                case "SSK":
                    code = "EC";
                    break;
                case "STA":
                    code = "0C";
                    break;
                case "STB":
                    code = "78";
                    break;
                case "STCH":
                    code = "54";
                    break;
                case "STF":
                    code = "80";
                    break;
                case "STI":
                    code = "D4";
                    break;
                case "STL":
                    code = "14";
                    break;
                case "STS":
                    code = "7C";
                    break;
                case "STSW":
                    code = "E8";
                    break;
                case "STT":
                    code = "84";
                    break;
                case "STX":
                    code = "10";
                    break;
                case "SUB":
                    code = "1C";
                    break;
                case "SUBF":
                    code = "5C";
                    break;
                case "TD":
                    code = "E0";
                    break;
                case "TIX":
                    code = "2C";
                    break;
                case "WD":
                    code = "DC";
                    break;
                case "ADD":
                    code = "18";
                    break;
                case "ADDF":
                    code = "58";
                    break;
                case "AND":
                    code = "40";
                    break;
                case "COMP":
                    code = "28";
                    break;
                case "COMPF":
                    code = "88";
                    break;
                case "DIV":
                    code = "24";
                    break;
                case "DIVF":
                    code = "64";
                    break;
                case "J":
                    code = "3C";
                    break;
                case "JEQ":
                    code = "30";
                    break;
                case "JGT":
                    code = "34";
                    break;
                case "JLT":
                    code = "38";
                    break;
                case "JSUB":
                    code = "48";
                    break;
                case "LDA":
                    code = "00";
                    break;
                case "LDB":
                    code = "68";
                    break;
                case "LDCH":
                    code = "50";
                    break;
                case "LDF":
                    code = "70";
                    break;
                case "LDL":
                    code = "08";
                    break;
                case "LDS":
                    code = "6C";
                    break;
                case "LDT":
                    code = "74";
                    break;
                case "LDX":
                    code = "04";
                    break;
                case "LPS":
                    code = "D0";
                    break;
                case "MUL":
                    code = "20";
                    break;
                case "MULF":
                    code = "60";
                    break;
                case "OR":
                    code = "44";
                    break;
                default:
                    code = "error";
                    break;
            }

            return code;
        }//codigo objeto formato 3/4
        public (string Resultado, int TerminosR, int SimbolosExternos) EvaluarEQU(string expresion, string tipo)
        {
            string expresionTransformada = TransformarExpresion(expresion, tipo);
            if (expresionTransformada != "Error")
            {
                var (tipoExpresion, terminosR, simbolosExternos) = DeterminarTipoExpresion(expresion);
                string resultado = EvaluarExpresionMatematica(expresionTransformada);
                return (resultado, terminosR, simbolosExternos);
            }
            return ("Error", 0, 0);
        }

        private string TransformarExpresion(string expresion, string tipo)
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
                else if (EsSimbolo(token, out int valorSimbolo, tipo))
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
            if (int.TryParse(token, out valor)) return true;
            if (token.StartsWith("0x", StringComparison.OrdinalIgnoreCase) &&
                int.TryParse(token.Substring(2), System.Globalization.NumberStyles.HexNumber, null, out valor)) return true;
            valor = 0;
            return false;
        }

        private bool EsSimbolo(string token, out int valor, string tipo)
        {
            foreach (DataGridViewRow row in form.dataGridView2.Rows)
            {
                if (row.Cells[0].Value?.ToString() == token && row.Cells["SE"].Value?.ToString() == "No" && row.Cells["CONTROLSE"].Value?.ToString() == ControlSeccion) // Supone que el símbolo está en la primera columna
                {
                    if (row.Cells["TIPO"].Value?.ToString() == "A")
                    {
                        valor = Convert.ToInt32(row.Cells[1].Value.ToString(), 16); // Valor en hex, convertir a decimal
                        return true;
                    }
                    valor = Convert.ToInt32(row.Cells[1].Value.ToString(), 16); // Valor en hex, convertir a decimal
                    int numBloque = Convert.ToInt32(row.Cells["NUMBLOQUE"].Value);
                    valor += GetDireccionInicialBloque(numBloque);
                    return true;
                }
                else if (row.Cells[0].Value?.ToString() == token && row.Cells["SE"].Value?.ToString() == "Si" && row.Cells["CONTROLSE"].Value?.ToString() == ControlSeccion)
                {
                    valor = 0;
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

        public (string Tipo, int TerminosR, int SimbolosExternos) DeterminarTipoExpresion(string expresion)
        {
            List<string> tokens = TokenizarTipo(expresion);
            int terminosRelativos = 0;
            int terminosAbsolutos = 0;
            int balanceRelativos = 0;
            int simbolosExternos = 0;
            bool tieneError = false;

            for (int i = 0; i < tokens.Count; i++)
            {
                string token = tokens[i];

                if (EsOperadorTipo(token) || token == "(" || token == ")")
                {
                    continue;
                }

                int signo = ObtenerSigno(tokens, i);
                if (EsConstanteTipo(token, out _))
                {
                    terminosAbsolutos++;
                }
                else if (EsSimboloTipo(token, out _, out string tipo, out bool esExterno))
                {
                    if (esExterno)
                    {
                        simbolosExternos++;
                    }

                    if (tipo == "R")
                    {
                        terminosRelativos++;
                        balanceRelativos += signo;
                    }
                    else
                    {
                        terminosAbsolutos++;
                    }
                }
                else
                {
                    tieneError = true;
                }
            }

            if (tieneError)
                return ("Error", 0, 0);

            if (terminosRelativos == 0)
                return ("A", 0, simbolosExternos);

            if (balanceRelativos == 0)
                return ("A", 0, simbolosExternos);

            if (balanceRelativos == 1)
                return ("R", terminosRelativos, simbolosExternos);

            return ("Error", 0, 0);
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
            return int.TryParse(token, out valor) ||
                   (token.StartsWith("0x") && int.TryParse(token.Substring(2), System.Globalization.NumberStyles.HexNumber, null, out valor));
        }

        private bool EsSimboloTipo(string token, out int valor, out string tipo, out bool esExterno)
        {
            foreach (DataGridViewRow row in form.dataGridView2.Rows)
            {
                if (row.Cells["DIRECCION"].Value?.ToString() == token && row.Cells["SE"].Value?.ToString() == "No" && row.Cells["CONTROLSE"].Value?.ToString() == ControlSeccion)
                {
                    valor = Convert.ToInt32(row.Cells["DIRECCION_TAMBSIM"].Value.ToString(), 16);
                    tipo = row.Cells["TIPO"].Value?.ToString().ToUpper();
                    esExterno = false;

                    // Si es relativo, sumar dirección del bloque
                    if (tipo == "R" && row.Cells["NUMBLOQUE"].Value != null)
                    {
                        int numBloque = Convert.ToInt32(row.Cells["NUMBLOQUE"].Value);
                        valor += GetDireccionInicialBloque(numBloque);
                    }

                    return true;
                }
                else if (row.Cells["DIRECCION"].Value?.ToString() == token && row.Cells["SE"].Value?.ToString() == "Si" && row.Cells["CONTROLSE"].Value?.ToString() == ControlSeccion)
                {
                    valor = 0;
                    tipo = "A";
                    esExterno = row.Cells["SE"].Value?.ToString() == "Si";
                    return true;
                }
            }
            valor = 0;
            tipo = null;
            esExterno = false;
            return false;
        }

        private List<string> TokenizarTipo(string expresion)
        {
            return new List<string>(Regex.Split(expresion, @"([\+\-\*/\(\)])").Where(t => !string.IsNullOrWhiteSpace(t)));
        }

        private bool EsExpresion(string operando)
        {
            return operando.Contains("+") || operando.Contains("-") || operando.Contains("*") || operando.Contains("/") || operando.Contains("(") || operando.Contains(")");
        }
        
        // Método para obtener la dirección inicial de un bloque
        private int GetDireccionInicialBloque(int numBloque)
        {
            foreach (DataGridViewRow row in form.dataGridView3.Rows)
            {
                if (row.Cells["NUMEROBLOQUE"].Value != null &&
                    Convert.ToInt32(row.Cells["NUMEROBLOQUE"].Value) == numBloque)
                {
                    return Convert.ToInt32(row.Cells["DIRINICIO"].Value.ToString(), 16);
                }
            }
            return 0; // Si no encuentra el bloque
        }

        // Método para obtener el número de bloque de una instrucción
        private int GetNumBloqueInstruccion(DataGridViewRow row)
        {
            if (row.Cells["BLOQUE"].Value != null)
            {
                return Convert.ToInt32(row.Cells["BLOQUE"].Value);
            }
            return 0; // Bloque por defecto
        }
        private string ObtenerBloqueInicio(string buscar)
        {
            foreach (DataGridViewRow row in form.dataGridView5.Rows)
            {
                if (row.Cells["NOMBRESECCION"].Value != null && row.Cells["NOMBRESECCION"].Value.ToString().Equals(buscar))
                {
                    return row.Cells["CONTROLSECCION"].Value.ToString();
                }
            }
            return null;
        }
    }
}
