using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practica03
{
    public partial class ProgramaObjeto : Form
    {
        private Form1 form; // Referencia al formulario
        int control = 0;
        public ProgramaObjeto(Form1 form)
        {
            this.form = form;
        }
        public void Ejecutar()
        {
            //Recorrer toda la dgv_int y buscar la primera aparicion de "CSECT"
            int rowCSECT = 0;
            for (int i = 0; i < form.dataGridView1.Rows.Count; i++)
            {
                string instruccion = form.dataGridView1.Rows[i].Cells["INSTRUCCION"]?.Value?.ToString() ?? "";
                if (instruccion == "CSECT")
                {
                    rowCSECT = i;
                }
            }

            objArchivo(rowCSECT);

            //Recorrer otra vez toda la dgv_int para saber entre que rangos hay nuevas secciones, es decir, que rows componen el primer y segundo csect, el segundo y el tercero... etc. hasta llegar al ultimo que seria el que esta antes de end.
            //Si no hay csect , se hace un solo archivo
            //Guardar en un dicccionario la row del csect y la row antes del siguiente o end segun corresponda
            Dictionary<int, int> csectRanges = new Dictionary<int, int>();
            for (int i = 0; i < form.dataGridView1.Rows.Count; i++)
            {
                string instruccion = form.dataGridView1.Rows[i].Cells["INSTRUCCION"]?.Value?.ToString() ?? "";
                if (instruccion == "CSECT")
                {
                    int startRow = i;
                    int endRow = -1;

                    // Buscar la siguiente CSECT o END
                    for (int j = i + 1; j < form.dataGridView1.Rows.Count; j++)
                    {
                        string nextInstruccion = form.dataGridView1.Rows[j].Cells["INSTRUCCION"]?.Value?.ToString() ?? "";
                        if (nextInstruccion == "CSECT" || nextInstruccion == "END")
                        {
                            endRow = j - 1; // La fila antes de la siguiente CSECT o END
                            break;
                        }
                    }

                    if (endRow == -1) // Si no se encontró un END, usar la última fila
                        endRow = form.dataGridView1.Rows.Count - 1;

                    csectRanges.Add(startRow, endRow);
                }
            }

            //Ahora ya con los rangos llamar a objArchivo tantas veces como csectRanges haya. Y se le pasa el rango primero del primero, despues del segundo, etc.

            foreach (var range in csectRanges)
            {
                int startRow = range.Key;
                int endRow = range.Value;

                // Llamar a la función objArchivo con el rango correspondiente
                objArchivo2(startRow, endRow);
            }
            
        }

        private void objArchivo(int rou)
        {
            List<string> lineas = new List<string>();

            //Primera etiq para el nombre del obj y el H
            string primeraEtiqueta = form.dataGridView1.Rows[0].Cells["ETIQUETA"]?.Value?.ToString() ?? "";
            string primeraEtiquetaRaw = form.dataGridView1.Rows[0].Cells["ETIQUETA"]?.Value?.ToString() ?? "";
            if (primeraEtiqueta.Length > 6)
                primeraEtiqueta = primeraEtiqueta.Substring(0, 6);
            else
                primeraEtiqueta = primeraEtiqueta.PadRight(6, '_');

            //Final pa saber el tamaño
            int contBlq1 = 0;
            string sizeHex = "";

            //Sumar las celdas 2 y 3 de la ultima row de tabla de bloques
            string direccionFinal = "";
            for (int m = 0; m < form.dataGridView3.Rows.Count-1; m++)
            {
                if (form.dataGridView3.Rows[m + 1].Cells["DIRINICIO"].Value?.ToString() != "")
                {
                    //Esto significa que estamos en la ultima de esa seccion
                    direccionFinal = form.dataGridView3.Rows[m].Cells["SIZEBLOQUE"]?.Value?.ToString() ?? "000000";
                    break;
                }

            }

            //Calcular el tamaño del programa, esta en label progTam, pero hay que quitarle el "Tamaño del programa: "
            //string size = progTam.Text.Replace("Tamaño del programa: ", "");
            //size = size.Trim();
            //string tamaño = size.PadLeft(6, '0');

            //H
            lineas.Add($"H{primeraEtiqueta}000000{direccionFinal}");

            //progTam.Text = $"Tamaño de {primeraEtiquetaRaw}: " + direccionFinal;

            //Rs y Ds
            //Recorrer todo el dgv_int hasta rou, por cada intruccion EXTDEF se agrega una linea que empieza por D, segudio de las etiquetas que aparecen en el operando junto con su dir que aparece en tabsim. Las etiquetas ocupan 6 espacios, si no cabe se deja incompleto
            //por cada instruccion EXTREF se agrega una linea que empieza por R, seguido de las etiquetas que aparecen en el operando pero sin la dir que aparece en tabsim. Las etiquetas ocupan 6 espacios, si no cabe se deja incompleto

            foreach (DataGridViewRow row in form.dataGridView1.Rows)
            {
                if (row.Index == rou) { break; }
                string instruccion = row.Cells["INSTRUCCION"]?.Value?.ToString() ?? "";
                string operando = row.Cells["OPERANDO"]?.Value?.ToString() ?? "";

                if (instruccion == "EXTDEF")
                {
                    string[] etiquetas = operando.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    string lineaD = "D";
                    foreach (string etiqueta in etiquetas)
                    {
                        string etiquetaLimpiada = etiqueta.Trim();
                        if (etiquetaLimpiada.Length > 6)
                            etiquetaLimpiada = etiquetaLimpiada.Substring(0, 6);
                        else
                            etiquetaLimpiada = etiquetaLimpiada.PadRight(6, '_');
                        foreach (DataGridViewRow row2 in form.dataGridView2.Rows)
                        {
                            /*if (row2.Index == 0) { continue; }
                            string bloque = row2.Cells["NUMBLOQUE"]?.Value?.ToString() ?? "";
                            if (bloque == form.codetext1) { break; }*/


                            string simbolo = row2.Cells["DIRECCION"]?.Value?.ToString() ?? "";
                            if (etiqueta == simbolo && row2.Cells["CONTROLSE"]?.Value?.ToString() == "0")
                            {
                                string dirSim = row2.Cells["DIRECCION_TAMBSIM"]?.Value?.ToString() ?? "000000";
                                dirSim = dirSim.PadLeft(6, '0');
                                lineaD += $"{etiquetaLimpiada}{dirSim}";
                                break;
                            }

                        }


                    }
                    lineas.Add(lineaD);
                }
                else if (instruccion == "EXTREF")
                {
                    string[] etiquetas = operando.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    string lineaR = "R";
                    foreach (string etiqueta in etiquetas)
                    {
                        string etiquetaLimpiada = etiqueta.Trim();
                        if (etiquetaLimpiada.Length > 6)
                            etiquetaLimpiada = etiquetaLimpiada.Substring(0, 6);
                        else
                            etiquetaLimpiada = etiquetaLimpiada.PadRight(6, '_');

                        lineaR += $"{etiquetaLimpiada}";
                    }
                    lineas.Add(lineaR);
                }
            }


            //Tss
            int i = 0;
            while (i < rou)
            {
                //Ignoramos los ---
                while (i < form.dataGridView1.Rows.Count && (form.dataGridView1.Rows[i].Cells["CODOB"]?.Value?.ToString() ?? form.codetext1) == form.codetext1)
                    i++;

                if (i >= form.dataGridView1.Rows.Count) break; // No hay más códigos objeto

                //Sacar la dirInicio del bloque

                string bloque = form.dataGridView1.Rows[i].Cells["BLOQUE"]?.Value?.ToString() ?? "0";
                string dirInicio = "";
                foreach (DataGridViewRow row in form.dataGridView3.Rows)
                {
                    if (row.Cells[0].Value?.ToString() == bloque)
                    {
                        dirInicio = row.Cells["DIRINICIO"]?.Value?.ToString() ?? "000000";
                        break;
                    }
                }

                string cpInicial = form.dataGridView1.Rows[i].Cells["CP"]?.Value?.ToString() ?? "000000";

                //sumar cpInicial con la dirInicio del bloque
                int cpValor = Convert.ToInt32(cpInicial, 16) + Convert.ToInt32(dirInicio, 16);
                string cpFinal = cpValor.ToString("X");
                cpFinal = cpFinal.PadLeft(6, '0');

                //Concatenaciones de objs
                string contenidoT = "";
                int caracteresUsados = 0;

                while (i < rou)
                {
                    string codigoObjeto = form.dataGridView1.Rows[i].Cells["CODOB"]?.Value?.ToString() ?? form.codetext1;
                    string instruccion = form.dataGridView1.Rows[i].Cells["INSTRUCCION"]?.Value?.ToString() ?? "";

                    if (codigoObjeto == form.codetext1)
                    {
                        //Cortan
                        if (instruccion == "RESB" || instruccion == "RESW" || instruccion == "ORG" || instruccion == "USE")
                            break;
                    }
                    else
                    {
                        //Borrar todos los *, *SE, *R, SE, R
                        string codigoObjetoLimpio = codigoObjeto.Replace("*", "").Replace("SE", "").Replace("R", "").Trim();
                        //Agregar el codigo objeto limpio a la cadena
                        contenidoT += codigoObjetoLimpio;
                        //Contar los caracteres
                        caracteresUsados += codigoObjetoLimpio.Length;

                    }
                    //max de 30 bytes

                    if (caracteresUsados >= 60)
                        break;

                    i++;
                }

                if (contenidoT.Length > 0)
                {
                    //int longitudBytes = (contenidoT.Length / 2);
                    int longitudBytes = (int)Math.Ceiling(contenidoT.Length / 2.0);
                    string longitudHex = longitudBytes.ToString("X2");
                    lineas.Add($"T{cpFinal}{longitudHex}{contenidoT}");
                }
            }

            //Mss
            for (int j = 0; j < rou; j++)
            {
                string codigoObjeto = form.dataGridView1.Rows[j].Cells["CODOB"]?.Value?.ToString() ?? "";
                string formato = form.dataGridView1.Rows[j].Cells["FORMATO"]?.Value?.ToString() ?? "";
                string bloque = form.dataGridView1.Rows[j].Cells["BLOQUE"]?.Value?.ToString() ?? "0";
                string operando = form.dataGridView1.Rows[j].Cells["OPERANDO"]?.Value?.ToString() ?? "";
                string dirInicio = "";
                foreach (DataGridViewRow row in form.dataGridView3.Rows)
                {
                    if (row.Cells[0].Value?.ToString() == bloque)
                    {
                        dirInicio = row.Cells["DIRINICIO"]?.Value?.ToString() ?? "000000";
                        break;
                    }
                }

                string cpInicial = form.dataGridView1.Rows[j].Cells["CP"]?.Value?.ToString() ?? "000000";
                string[] etiquetas = operando.Split(new char[] { ',', ' ', '+', '-', '*', '/', '(', ')' }, StringSplitOptions.RemoveEmptyEntries);

                string[] etiquetasRaw = ObtenerEtiquetasConSigno(operando);


                for (int l = 0; l < etiquetas.Length; l++)
                {
                    etiquetas[l] = etiquetas[l].TrimStart('#', '@');
                }

                //sumar cpInicial con la dirInicio del bloque
                int cpValor = Convert.ToInt32(cpInicial, 16) + Convert.ToInt32(dirInicio, 16);

                if (codigoObjeto.Contains("SE") || codigoObjeto.Contains("R"))
                {
                    //Contar cuantos SE y cuantos R hay en ese codigo objeto
                    int countSE = codigoObjeto.Split(new[] { "SE" }, StringSplitOptions.None).Length - 1;
                    int countR = codigoObjeto.Split(new[] { "R" }, StringSplitOptions.None).Length - 1;

                    string etiquetaExt = "";



                    foreach (var etiqueta in etiquetas)
                    {
                        //buscar la etiqueta en dgv_Sim, si se encuentra, y su bloque es 99, agregar la M
                        foreach (DataGridViewRow row in form.dataGridView2.Rows)
                        {
                            string simbolo = row.Cells[0]?.Value?.ToString() ?? "";
                            if (etiqueta == simbolo)
                            {
                                if (formato == "formato4")
                                {
                                    string block = row.Cells["NUMBLOQUE"].Value.ToString();
                                    if (block == form.codetext1)
                                    {
                                        etiquetaExt = etiqueta;
                                        string etiquetaConSigno = etiquetasRaw.FirstOrDefault(e => e.EndsWith(etiquetaExt));
                                        string cpModificado = (cpValor + 1).ToString("X6"); //+1 al cp
                                        lineas.Add($"M{cpModificado}05{etiquetaConSigno}");
                                    }
                                    else
                                    {
                                        etiquetaExt = etiqueta;
                                        string cpModificado = (cpValor + 1).ToString("X6"); //+1 al cp
                                        lineas.Add($"M{cpModificado}05+{primeraEtiqueta}");
                                    }
                                }
                                else
                                {
                                    string block = row.Cells[3].Value.ToString();
                                    if (block == form.codetext1)
                                    {
                                        etiquetaExt = etiqueta;
                                        string etiquetaConSigno = etiquetasRaw.FirstOrDefault(e => e.EndsWith(etiquetaExt));
                                        string cpModificado = (cpValor).ToString("X6"); //+1 al cp
                                        lineas.Add($"M{cpModificado}06{etiquetaConSigno}");
                                    }
                                    else
                                    {
                                        etiquetaExt = etiqueta;
                                        string cpModificado = (cpValor).ToString("X6"); //+1 al cp
                                        lineas.Add($"M{cpModificado}06+{primeraEtiqueta}");
                                    }
                                }

                                break;
                            }
                        }

                    }
                }
            }

            // E
            string direccionInicio = "";
            bool tieneOperando = false;
            for (int j = 0; j < form.dataGridView1.Rows.Count; j++) //Busca el END. Si, era mas optimo buscar rows.count - 1. Pero para eso tenemos tecnologia.
            {
                string instruccion = form.dataGridView1.Rows[j].Cells["INSTRUCCION"]?.Value?.ToString() ?? "";
                string operando = form.dataGridView1.Rows[j].Cells["OPERANDO"]?.Value?.ToString() ?? "";

                string dirInicio = "";


                //sumar cpInicial con la dirInicio del bloque

                if (instruccion == "END")
                {
                    if (operando == "") break;
                    tieneOperando = true; //Si tiene operando, si o si va a ser o la dir del operando o FFFFFF

                    foreach (DataGridViewRow row in form.dataGridView2.Rows)
                    {
                        string simbolo = row.Cells["DIRECCION"]?.Value?.ToString() ?? "";
                        if (operando == simbolo)
                        {
                            direccionInicio = row.Cells["DIRECCION_TAMBSIM"]?.Value?.ToString();
                            string bloque = row.Cells["NUMBLOQUE"]?.Value?.ToString();
                            foreach (DataGridViewRow rowB in form.dataGridView3.Rows)
                            {
                                if (rowB.Cells["NUMEROBLOQUE"].Value?.ToString() == bloque)
                                {
                                    dirInicio = rowB.Cells["DIRINICIO"]?.Value?.ToString() ?? "000000";
                                    break;
                                }
                            }
                            int cpValor = Convert.ToInt32(direccionInicio, 16) + Convert.ToInt32(dirInicio, 16);
                            string cpFIN = cpValor.ToString("X6");
                            direccionInicio = cpFIN.PadLeft(6, '0');
                            break;

                        }
                        else //No se encontró en tabsim
                            direccionInicio = "FFFFFF";
                    }
                }

            }
            if (!tieneOperando) //Si END no tuvo operando busca la primer instruccion ejecutable. Si, en otro for, viva la memoria
            {
                for (int j = 0; j < form.dataGridView1.Rows.Count; j++)
                {
                    string instruccion = form.dataGridView1.Rows[j].Cells["INSTRUCCION"]?.Value?.ToString() ?? "";
                    string operando = form.dataGridView1.Rows[j].Cells["OPERANDO"]?.Value?.ToString() ?? "";

                    if (instruccion != "START" && instruccion != "END" && instruccion != "BASE" &&
                    instruccion != "RESW" && instruccion != "RESB" && instruccion != "WORD" &&
                    instruccion != "BYTE" && instruccion != "EQU" && instruccion != "ORG")
                    {
                        direccionInicio = form.dataGridView1.Rows[j].Cells["CP"]?.Value?.ToString() ?? "000000";
                        direccionInicio = direccionInicio.PadLeft(6, '0');
                        break;
                    }
                }
            }
            lineas.Add($"E{direccionInicio}");

            //form.richTextBox2.Text += $"\n\n\n->{primeraEtiquetaRaw}.obj\n\n";
            form.richTextBox2.Text += string.Join(Environment.NewLine, lineas);
        }
        private void objArchivo2(int inicio, int final)
        {
            List<string> lineas = new List<string>();


            //Primera etiq para el nombre del obj y el H
            string primeraEtiqueta = form.dataGridView1.Rows[inicio].Cells["ETIQUETA"]?.Value?.ToString() ?? "";
            string primeraEtiquetaRaw = form.dataGridView1.Rows[inicio].Cells["ETIQUETA"]?.Value?.ToString() ?? "";
            if (primeraEtiqueta.Length > 6)
                primeraEtiqueta = primeraEtiqueta.Substring(0, 6);
            else
                primeraEtiqueta = primeraEtiqueta.PadRight(6, '_');

            //Final pa saber el tamaño
            int contBlq1 = 0;
            string sizeHex = "";

            //Sumar las celdas 2 y 3 de la ultima row de tabla de bloques

            foreach (DataGridViewRow row in form.dataGridView3.Rows)
            {
                /*if (row.Cells["DIRINICIO"].Value?.ToString() == "-") { contBlq1++; }
                if (contBlq1 < 3) { continue; }*/
                if (row.Cells["CONTROLBLOQUE"].Value?.ToString() == "1")
                {
                    string bloque = row.Cells["NUMEROBLOQUE"]?.Value?.ToString() ?? "0";
                    string dirInicio = row.Cells["DIRINICIO"]?.Value?.ToString() ?? "000000";
                    string size = row.Cells["SIZEBLOQUE"]?.Value?.ToString() ?? "000000";
                    int sizeFinal = Convert.ToInt32(size, 16) + Convert.ToInt32(dirInicio, 16);
                    sizeHex = sizeFinal.ToString("X");
                    //progTam.Text = "Tamaño del programa: " + sizeHex;
                }
            }




            string direccionFinal = sizeHex;
            direccionFinal = direccionFinal.PadLeft(6, '0');

            //Calcular el tamaño del programa, esta en label progTam, pero hay que quitarle el "Tamaño del programa: "
            //string size = progTam.Text.Replace("Tamaño del programa: ", "");
            //size = size.Trim();
            //string tamaño = size.PadLeft(6, '0');

            //H
            lineas.Add($"H{primeraEtiqueta}000000{direccionFinal}");

            //progTam2.Text = $"Tamaño de {primeraEtiquetaRaw}: " + sizeHex;

            //Rs y Ds
            //Recorrer todo el dgv_int hasta rou, por cada intruccion EXTDEF se agrega una linea que empieza por D, segudio de las etiquetas que aparecen en el operando junto con su dir que aparece en tabsim. Las etiquetas ocupan 6 espacios, si no cabe se deja incompleto
            //por cada instruccion EXTREF se agrega una linea que empieza por R, seguido de las etiquetas que aparecen en el operando pero sin la dir que aparece en tabsim. Las etiquetas ocupan 6 espacios, si no cabe se deja incompleto

            foreach (DataGridViewRow row in form.dataGridView1.Rows)
            {
                if (row.Index < inicio) { continue; }
                if (row.Index == final) { break; }
                string instruccion = row.Cells["INSTRUCCION"]?.Value?.ToString() ?? "";
                string operando = row.Cells["OPERANDO"]?.Value?.ToString() ?? "";
                int contSim = 0;

                if (instruccion == "EXTDEF")
                {
                    string[] etiquetas = operando.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    string lineaD = "D";
                    foreach (string etiqueta in etiquetas)
                    {
                        string etiquetaLimpiada = etiqueta.Trim();
                        if (etiquetaLimpiada.Length > 6)
                            etiquetaLimpiada = etiquetaLimpiada.Substring(0, 6);
                        else
                            etiquetaLimpiada = etiquetaLimpiada.PadRight(6, '_');
                        foreach (DataGridViewRow row2 in form.dataGridView2.Rows)
                        {
                            /*if (row2.Cells["NUMBLOQUE"].Value?.ToString() == "-") { contSim++; }
                            if (contSim < 2) { continue; }*/


                            string simbolo = row2.Cells["DIRECCION"]?.Value?.ToString() ?? "";
                            if (etiqueta == simbolo && row2.Cells["CONTROLSE"]?.Value?.ToString() != "0")
                            {
                                string dirSim = row2.Cells["DIRECCION_TAMBSIM"]?.Value?.ToString() ?? "000000";
                                string bloque = row2.Cells["NUMBLOQUE"]?.Value?.ToString() ?? "0";

                                int contBlq = 0;
                                foreach (DataGridViewRow rowB in form.dataGridView3.Rows)
                                {
                                    /*if (rowB.Cells["DIRINICIO"].Value?.ToString() != "") { contBlq++; }
                                    if (contBlq < 3) { continue; }*/
                                    if (rowB.Cells["NUMEROBLOQUE"].Value?.ToString() == bloque)
                                    {
                                        //Sumarle la direccion de inicio del bloque
                                        string dirInicio = rowB.Cells["DIRINICIO"]?.Value?.ToString() ?? "000000";
                                        int cpValor = Convert.ToInt32(dirSim, 16) + Convert.ToInt32(dirInicio, 16);
                                        dirSim = cpValor.ToString("X6");

                                    }
                                }


                                dirSim = dirSim.PadLeft(6, '0');
                                lineaD += $"{etiquetaLimpiada}{dirSim}";
                                break;
                            }

                        }

                        contSim = 0;
                    }
                    lineas.Add(lineaD);
                }
                else if (instruccion == "EXTREF")
                {
                    string[] etiquetas = operando.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    string lineaR = "R";
                    foreach (string etiqueta in etiquetas)
                    {
                        string etiquetaLimpiada = etiqueta.Trim();
                        if (etiquetaLimpiada.Length > 6)
                            etiquetaLimpiada = etiquetaLimpiada.Substring(0, 6);
                        else
                            etiquetaLimpiada = etiquetaLimpiada.PadRight(6, '_');

                        lineaR += $"{etiquetaLimpiada}";
                    }
                    lineas.Add(lineaR);
                }
            }


            //Tss
            int i = inicio;
            while (i < final)
            {
                //Ignoramos los ---
                while (i < form.dataGridView1.Rows.Count && (form.dataGridView1.Rows[i].Cells["CODOB"]?.Value?.ToString() ?? form.codetext1) == form.codetext1)
                    i++;

                if (i >= form.dataGridView1.Rows.Count) break; // No hay más códigos objeto

                //Sacar la dirInicio del bloque

                string bloque = form.dataGridView1.Rows[i].Cells["BLOQUE"]?.Value?.ToString() ?? "0";
                string dirInicio = "";
                int contBlq = 0;
                foreach (DataGridViewRow row in form.dataGridView3.Rows)
                {
                    if (row.Cells["DIRINICIO"].Value?.ToString() != "" && row.Cells["NUMEROBLOQUE"].Value?.ToString() != "")
                    {
                        if (row.Cells["NUMEROBLOQUE"].Value?.ToString() == bloque)
                        {
                            dirInicio = row.Cells["DIRINICIO"]?.Value?.ToString() ?? "000000";
                            break;
                        }
                    }
                }

                string cpInicial = form.dataGridView1.Rows[i].Cells["CP"]?.Value?.ToString() ?? "000000";

                //sumar cpInicial con la dirInicio del bloque
                int cpValor = Convert.ToInt32(cpInicial, 16) + Convert.ToInt32(dirInicio, 16);
                string cpFinal = cpValor.ToString("X");
                cpFinal = cpFinal.PadLeft(6, '0');

                //Concatenaciones de objs
                string contenidoT = "";
                int caracteresUsados = 0;

                while (i <= final)
                {
                    string codigoObjeto = form.dataGridView1.Rows[i].Cells["CODOB"]?.Value?.ToString() ?? form.codetext1;
                    string instruccion = form.dataGridView1.Rows[i].Cells["INSTRUCCION"]?.Value?.ToString() ?? "";

                    if (codigoObjeto == form.codetext1)
                    {
                        //Cortan
                        if (instruccion == "RESB" || instruccion == "RESW" || instruccion == "ORG" || instruccion == "USE")
                            break;
                    }
                    else
                    {
                        //Borrar todos los *, *SE, *R, SE, R
                        string codigoObjetoLimpio = codigoObjeto.Replace("*", "").Replace("SE", "").Replace("R", "").Trim();
                        //Agregar el codigo objeto limpio a la cadena
                        contenidoT += codigoObjetoLimpio;
                        //Contar los caracteres
                        caracteresUsados += codigoObjetoLimpio.Length;

                    }
                    //max de 30 bytes

                    if (caracteresUsados >= 60)
                        break;

                    i++;
                }

                if (contenidoT.Length > 0)
                {
                    //int longitudBytes = (contenidoT.Length / 2);
                    int longitudBytes = (int)Math.Ceiling(contenidoT.Length / 2.0);
                    string longitudHex = longitudBytes.ToString("X2");
                    lineas.Add($"T{cpFinal}{longitudHex}{contenidoT}");
                }
            }

            //Mss
            for (int j = inicio; j <= final; j++)
            {
                string codigoObjeto = form.dataGridView1.Rows[j].Cells["CODOB"]?.Value?.ToString() ?? "";
                string formato = form.dataGridView1.Rows[j].Cells["FORMATO"]?.Value?.ToString() ?? "";
                string bloque = form.dataGridView1.Rows[j].Cells["BLOQUE"]?.Value?.ToString() ?? "";
                string operando = form.dataGridView1.Rows[j].Cells["OPERANDO"]?.Value?.ToString() ?? "";
                string dirInicio = "";
                int contBlq = 0;
                foreach (DataGridViewRow row in form.dataGridView3.Rows)
                {
                    if (row.Cells["DIRINICIO"].Value?.ToString() != "" && row.Cells["NUMEROBLOQUE"].Value?.ToString() != "")
                    {
                        if (row.Cells["NUMEROBLOQUE"].Value?.ToString() == bloque)
                        {
                            dirInicio = row.Cells["DIRINICIO"]?.Value?.ToString() ?? "000000";
                            break;
                        }
                    }
                }

                string cpInicial = form.dataGridView1.Rows[j].Cells["CP"]?.Value?.ToString() ?? "000000";


                string[] etiquetas = operando.Split(new char[] { ',', ' ', '+', '-', '*', '/' }, StringSplitOptions.RemoveEmptyEntries);

                //Segunda version de etiquetas en las que se separen, tambien por los mismos caracteres pero que conserven su + y su -

                string[] etiquetasRaw = ObtenerEtiquetasConSigno(operando);



                for (int l = 0; l < etiquetas.Length; l++)
                {
                    etiquetas[l] = etiquetas[l].TrimStart('#', '@');
                }

                //sumar cpInicial con la dirInicio del bloque
                int cpValor = Convert.ToInt32(cpInicial, 16) + Convert.ToInt32(dirInicio, 16);

                if (codigoObjeto.Contains("SE") || codigoObjeto.Contains("R"))
                {
                    //Contar cuantos SE y cuantos R hay en ese codigo objeto
                    int countSE = codigoObjeto.Split(new[] { "SE" }, StringSplitOptions.None).Length - 1;
                    int countR = codigoObjeto.Split(new[] { "R" }, StringSplitOptions.None).Length - 1;

                    string etiquetaExt = "";
                    int contSim = 0;
                    foreach (var etiqueta in etiquetas)
                    {
                        //buscar la etiqueta en dgv_Sim, si se encuentra, y su bloque es 99, agregar la M
                        foreach (DataGridViewRow row in form.dataGridView2.Rows)
                        {
                            /*if (row.Cells["NUMBLOQUE"].Value?.ToString() == "-") { contSim++; }
                            if (contSim < 2) { continue; }*/
                            string simbolo = row.Cells["DIRECCION"]?.Value?.ToString() ?? "";
                            if (etiqueta == simbolo && row.Cells["CONTROLSE"]?.Value?.ToString() != "0")
                            {
                                if (formato == "formato4")
                                {
                                    string block = row.Cells["NUMBLOQUE"].Value.ToString();
                                    if (block == form.codetext1)
                                    {
                                        etiquetaExt = etiqueta;
                                        string etiquetaConSigno = etiquetasRaw.FirstOrDefault(e => e.EndsWith(etiquetaExt));

                                        string cpModificado = (cpValor + 1).ToString("X6"); //+1 al cp
                                        lineas.Add($"M{cpModificado}05{etiquetaConSigno}");
                                    }
                                    else
                                    {
                                        etiquetaExt = etiqueta;
                                        string cpModificado = (cpValor + 1).ToString("X6"); //+1 al cp
                                        lineas.Add($"M{cpModificado}05+{primeraEtiqueta}");
                                    }
                                }
                                else
                                {
                                    string block = row.Cells["NUMBLOQUE"].Value.ToString();
                                    if (block == form.codetext1)
                                    {
                                        etiquetaExt = etiqueta;
                                        string etiquetaConSigno = etiquetasRaw.FirstOrDefault(e => e.EndsWith(etiquetaExt));
                                        string cpModificado = (cpValor).ToString("X6"); //+1 al cp porque lke sumaba +1? Sepa, se lo quite
                                        lineas.Add($"M{cpModificado}06{etiquetaConSigno}");
                                    }
                                    else
                                    {
                                        etiquetaExt = etiqueta;
                                        string cpModificado = (cpValor).ToString("X6"); //+1 al cp
                                        lineas.Add($"M{cpModificado}06+{primeraEtiqueta}");
                                    }
                                }
                                contSim = 0;

                                break;
                            }
                        }

                    }
                }
            }

            // E
            string direccionInicio = "";
            bool tieneOperando = false;
            for (int j = inicio; j < final; j++) //Busca el END. Si, era mas optimo buscar rows.count - 1. Pero para eso tenemos tecnologia.
            {
                string instruccion = form.dataGridView1.Rows[j].Cells["INSTRUCCION"]?.Value?.ToString() ?? "";
                string operando = form.dataGridView1.Rows[j].Cells["OPERANDO"]?.Value?.ToString() ?? "";

                string dirInicio = "";


                //sumar cpInicial con la dirInicio del bloque

                int contSim = 0;
                int contBlq = 0;

                if (instruccion == "END")
                {
                    if (operando == "") break;
                    tieneOperando = true; //Si tiene operando, si o si va a ser o la dir del operando o FFFFFF

                    foreach (DataGridViewRow row in form.dataGridView2.Rows)
                    {
                        if (row.Cells["NUMBLOQUE"].Value?.ToString() == "-") { contSim++; }
                        if (contSim < 2) { continue; }
                        string simbolo = row.Cells["DIRECCION"]?.Value?.ToString() ?? "";
                        if (operando == simbolo)
                        {
                            direccionInicio = row.Cells["DIRECCION_TAMBSIM"]?.Value?.ToString();
                            string bloque = row.Cells["NUMBLOQUE"]?.Value?.ToString();
                            foreach (DataGridViewRow rowB in form.dataGridView3.Rows)
                            {
                                if (row.Cells["DIRECCION"].Value?.ToString() == "-") { contBlq++; }
                                if (contBlq < 3) { continue; }
                                if (rowB.Cells["NUMEROBLOQUE"].Value?.ToString() == bloque)
                                {
                                    dirInicio = rowB.Cells["DIRINICIO"]?.Value?.ToString() ?? "000000";
                                    break;
                                }
                            }
                            int cpValor = Convert.ToInt32(direccionInicio, 16) + Convert.ToInt32(dirInicio, 16);
                            string cpFIN = cpValor.ToString("X6");
                            direccionInicio = cpFIN.PadLeft(6, '0');
                            break;

                        }
                        else //No se encontró en tabsim
                            direccionInicio = "FFFFFF";
                    }



                }

            }
            if (!tieneOperando) //Si END no tuvo operando busca la primer instruccion ejecutable. Si, en otro for, viva la memoria
            {
                for (int j = 0; j < form.dataGridView1.Rows.Count; j++)
                {
                    string instruccion = form.dataGridView1.Rows[j].Cells["INSTRUCCION"]?.Value?.ToString() ?? "";
                    string operando = form.dataGridView1.Rows[j].Cells["OPERANDO"]?.Value?.ToString() ?? "";

                    if (instruccion != "START" && instruccion != "END" && instruccion != "BASE" &&
                    instruccion != "RESW" && instruccion != "RESB" && instruccion != "WORD" &&
                    instruccion != "BYTE" && instruccion != "EQU" && instruccion != "ORG")
                    {
                        direccionInicio = form.dataGridView1.Rows[j].Cells["CP"].Value?.ToString() ?? "000000";
                        direccionInicio = direccionInicio.PadLeft(6, '0');
                        break;
                    }
                }
            }
            lineas.Add($"E");
            form.richTextBox2.Text += $"\n";
            form.richTextBox2.Text += string.Join(Environment.NewLine, lineas);

        }
        static string[] ObtenerEtiquetasConSigno(string expresion)
        {
            List<string> resultado = new List<string>();
            Stack<int> signoStack = new Stack<int>();
            signoStack.Push(1); // signo global positivo

            int i = 0;
            int signoActual = 1;

            while (i < expresion.Length)
            {
                char c = expresion[i];

                if (c == '+')
                {
                    signoActual = 1;
                    i++;
                }
                else if (c == '-')
                {
                    signoActual = -1;
                    i++;
                }
                else if (c == '(')
                {
                    signoStack.Push(signoStack.Peek() * signoActual);
                    signoActual = 1; // se reinicia el signo local
                    i++;
                }
                else if (c == ')')
                {
                    signoStack.Pop();
                    i++;
                }
                else if (char.IsLetterOrDigit(c))
                {
                    // Leer el término completo
                    StringBuilder token = new StringBuilder();
                    while (i < expresion.Length && char.IsLetterOrDigit(expresion[i]))
                    {
                        token.Append(expresion[i]);
                        i++;
                    }

                    int signoFinal = signoStack.Peek() * signoActual;
                    resultado.Add((signoFinal == 1 ? "+" : "-") + token.ToString());
                    signoActual = 1; // Reset después de usar
                }
                else
                {
                    // Ignorar espacios y otros caracteres no válidos
                    i++;
                }
            }

            return resultado.ToArray();
        }
    }
}
