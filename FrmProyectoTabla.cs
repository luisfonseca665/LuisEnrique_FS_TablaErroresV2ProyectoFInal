using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace TablaErroresV2
{
    public partial class FrmProyectoTabla : Form
    {
        private readonly List<string> Keywords = new List<string> {
        "boolean", "byte", "char", "short", "int", "long", "float", "double",
        "String", "if", "else", "switch", "case", "default", "for", "do", "while", "break", "continue", "return", "try", "catch", "finally",
        "throw", "assert", "abstract", "class", "interface", "enum", "package", "import", "extends", "implements", "public", "private", "protected",
        "static", "final", "void", "new", "this", "super", "instanceof", "native", "strictfp", "synchronized", "transient", "volatile", "const", "goto",
        "main", "System", "out", "println", "Boolean","Byte","Character","Short","Integer","Long","Float","Double"};

        private const string ID = @"^[a-zA-Z_$][a-zA-Z0-9_$]*$";
        private const string TYPE = @"(int|boolean|float|double|char|byte|short|long|String|void|Double|Float|Boolean|Character|Short|Integer|Long)";
        private const string MOD = @"(public|private|protected)";

        private List<Errores> listaErrores = new List<Errores>();

        public FrmProyectoTabla()
        {
            InitializeComponent();
            dvgTablaErrores.AutoGenerateColumns = true;
        }


        private bool ValidarFormato(string codigo)
        {
            string codigoLimpio = codigo.Trim();

            if (string.IsNullOrEmpty(codigoLimpio))
            {
                MessageBox.Show("El código está vacío.", "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            string[] lineas = codigo.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            string ultimaLinea = lineas.Last().Trim();

            if (ultimaLinea != "}")
            {
                MessageBox.Show("El código debe terminar con una llave de cierre '}'", "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            string primeraLineaReal = "";
            foreach (var linea in lineas)
            {
                string l = linea.Trim();
                if (!string.IsNullOrEmpty(l) && !l.StartsWith("//"))
                {
                    primeraLineaReal = l;
                    break;
                }
            }

            if (!Regex.IsMatch(primeraLineaReal, @"^(package.*|((public|private|protected)\s+)?class\s+)"))
            {
                MessageBox.Show("El código debe iniciar con 'package' o 'class' o 'public class'", "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void btnSubir_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivos de Texto|*.txt|Todos|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtCodigo.Text = System.IO.File.ReadAllText(ofd.FileName);
            }
        }

        private void btnAnalizar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormato(txtCodigo.Text)) return;

            listaErrores.Clear();
            dvgTablaErrores.DataSource = null;
            string codigo = txtCodigo.Text;

            string[] lineas = codigo.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            int balanceLlaves = 0;

            for (int i = 0; i < lineas.Length; i++)
            {
                string linea = lineas[i].Trim();
                int numLinea = i+1;

                if (string.IsNullOrEmpty(linea) || linea.StartsWith("//")) continue;

                string limpia = linea.Replace(";", "").Replace("{", "").Replace("}", "");
                string[] toks = limpia.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                if (balanceLlaves >= 3 && Regex.IsMatch(linea, @"^(public|private|protected|class|void|static)\b"))
                {
                    //AgregarError(numLinea - 1, "Falta }", "Sintáctico", "No cumple con METODO");
                    balanceLlaves--;
                }
                balanceLlaves += (linea.Count(c => c == '{') - linea.Count(c => c == '}'));


                var tokens = Regex.Split(linea, @"[^a-zA-Z0-9_]").Where(t => !string.IsNullOrWhiteSpace(t));
                foreach (var token in tokens)
                {
                    if (Keywords.Contains(token)) continue;
                    if (double.TryParse(token, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out _)) continue;

                    if (char.IsDigit(token[0]))
                        AgregarError(numLinea, token, "Léxico", "Identificador no puede iniciar con número.");

                    if (!Regex.IsMatch(token, ID))
                        AgregarError(numLinea, token, "Léxico", $"No se puede usar {token}");
                }


                string reglaObjetivo = IdentificarRegla(linea);

                if (reglaObjetivo == "DPACKAGE")
                {
                    Match match = Regex.Match(linea, @"^\s*package\s*");
                    if (match.Success)
                    {
                        string nombrePaquete = linea.Substring(match.Length).Replace(";", "").Trim();
                        string primerToken = nombrePaquete.Split(' ')[0];

                        if (string.IsNullOrEmpty(primerToken))
                        {
                            AgregarError(numLinea, "Falta ID", "Sintáctico", "No cumple con DPACKAGE");
                        }
                        else if (Keywords.Contains(primerToken))
                        {
                            AgregarError(numLinea, primerToken, "Léxico", "El nombre del paquete no puede ser una palabra reservada.");
                        }

                        else if (!Regex.IsMatch(primerToken, ID))
                        {
                            AgregarError(numLinea, primerToken, "Léxico", "Identificador de paquete inválido");
                        }
                    }
                    if (!linea.TrimEnd().EndsWith(";"))
                        AgregarError(numLinea, "Falta ;", "Sintáctico", "No cumple con DPACKAGE");
                }


                if (reglaObjetivo == "CLASE")
                {
                    string declaracion = linea.TrimEnd('{').Trim();
                    string[] palabras = declaracion.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    if (palabras.Length > 0)
                    {
                        string ultimaPalabra = palabras.Last();
                        if (ultimaPalabra == "class" || Regex.IsMatch(ultimaPalabra, $"^{MOD}$"))
                            AgregarError(numLinea, "Falta ID", "Sintáctico", "No cumple con CLASE");
                        else if (Keywords.Contains(ultimaPalabra))
                            AgregarError(numLinea, ultimaPalabra, "Léxico", "Identificador de parámetro no puede ser palabra reservada");
                        else if (!Regex.IsMatch(ultimaPalabra, ID))
                            AgregarError(numLinea, ultimaPalabra, "Léxico", "Nombre de clase inválido.");
                    }
                    if (!linea.EndsWith("{"))
                    {
                        AgregarError(numLinea, "Falta {", "Sintáctico", "No cumple con CLASE");
                        balanceLlaves++;
                    }
                }


                if (reglaObjetivo == "METODO" || reglaObjetivo == "MAIN")
                {
                    string partePrevia = linea.Split('(')[0].Trim();
                    string parametros = linea.Contains("(") ? linea.Split('(')[1].Split(')')[0] : "";
                    string[] palabras = partePrevia.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    if (palabras.Length < 2)
                    {
                        AgregarError(numLinea, linea.Trim(), "Sintáctico","No cumple con METODO");
                    }
                    else
                    {
                        string tipoRetorno = palabras[palabras.Length-2];
                        string nombreMetodo = palabras.Last();

                        if (reglaObjetivo == "MAIN")
                        {
                            if (nombreMetodo != "main")
                            {
                                AgregarError(numLinea, nombreMetodo, "Sintáctico","No cumple con MAIN");
                            }

                            if (!partePrevia.Contains("public") ||
                                !partePrevia.Contains("static") ||
                                !partePrevia.Contains("void"))
                            {
                                AgregarError(numLinea, partePrevia, "Sintáctico","No cumple con MAIN");
                            }
                        }

                        if (reglaObjetivo == "METODO") {
                            if (Keywords.Contains(nombreMetodo))
                            {
                                AgregarError(numLinea, nombreMetodo, "Sintactico", $"no cumple con METODO");
                            }
                            else if (!Regex.IsMatch(nombreMetodo, ID))
                            {
                                AgregarError(numLinea, nombreMetodo, "Léxico", "Nombre de método inválido.");
                            }
                        }

                    }
                    int idxApertura = linea.IndexOf('(');
                    int idxCierre = linea.LastIndexOf(')');

                    if (idxApertura == -1)
                    {
                        AgregarError(numLinea, "Falta (", "Sintáctico", "No cumple con METODO");
                    }
                    else if (idxCierre == -1)
                    {
                        AgregarError(numLinea, "Falta )", "Sintáctico", "No cumple con METODO");
                    }
                    else if (idxApertura > idxCierre)
                    {
                        AgregarError(numLinea, "()", "Sintáctico", "No cumple con METODO");
                    }


                    if (!string.IsNullOrWhiteSpace(parametros))
                    {
                        string[] listaParams = parametros.Split(',');

                        foreach (string param in listaParams)
                        {
                            string p = param.Trim();
                            if (p == "") continue;

                            string[] partes = p.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                            if (partes.Length != 2)
                            {
                                AgregarError(numLinea, p, "Sintáctico","No cumple con PARAM");
                                continue;
                            }

                            string tipoP = partes[0];
                            string idP = partes[1];

                            if (!Keywords.Contains(tipoP) && !Regex.IsMatch(tipoP, ID))
                            {
                                AgregarError(numLinea, tipoP, "Sintáctico",$"No cumple con PARAM");
                            }
                            if (Keywords.Contains(idP))
                            {
                                AgregarError(numLinea, idP, "Léxico",$"Identificador de parámetro no puede ser palabra reservada");
                            }
                            if (!Regex.IsMatch(idP, ID))
                            {
                                AgregarError(numLinea, idP, "Léxico","Identificador de parámetro inválido.");
                            }
                        }
                    }


                    if (!linea.Trim().EndsWith("{"))
                    {
                        AgregarError(numLinea, "Falta {", "Sintáctico", "No cumple con METODO");
                        balanceLlaves++;
                    }
                }

                if (reglaObjetivo == "D_GLOB")
                {
                    string[] partes = linea.Split('=');
                    string parteDecl = partes[0].Trim().TrimEnd(';');
                    string[] palabras = parteDecl.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    if (palabras.Length > 0)
                    {
                        string ultimoToken = palabras.Last();
                        if (Keywords.Contains(ultimoToken))
                        {
                            AgregarError(numLinea, ultimoToken, "Léxico", "Identificador no puede ser palabra reservada");
                        }

                        if (Regex.IsMatch(ultimoToken, @"^\d+$"))
                        {
                            AgregarError(numLinea, ultimoToken, "Léxico", "Identificador no puede ser un número.");
                        }

                        else if (!Regex.IsMatch(ultimoToken, ID))
                        {
                            AgregarError(numLinea, ultimoToken, "Léxico", $"No se puede usar {ultimoToken}");
                        }
                    }

                    if (partes.Length > 1)
                    {
                        string parteAsig = partes[1].Trim().TrimEnd(';').TrimEnd('}');
                        if (string.IsNullOrWhiteSpace(parteAsig))
                            AgregarError(numLinea, "=", "Sintáctico", "No cumple con D_GLOB");
                    }

                    string lineaLimpia = linea.TrimEnd('}').Trim();
                    if (!lineaLimpia.EndsWith(";"))
                        AgregarError(numLinea, "Falta ;", "Sintáctico", "No cumple con D_GLOB");
                }


                if (reglaObjetivo == "REE")
                {

                    string lineaSinLlave = linea.TrimEnd('}').Trim();

                    if (!lineaSinLlave.EndsWith(";"))
                    {
                        AgregarError(numLinea, "Falta ;", "Sintáctico", "No cumple con REE");
                    }
                    if (!linea.EndsWith("}"))
                    {
                        AgregarError(numLinea, "Falta }", "Sintáctico", "No cumple con METODO.");
                        balanceLlaves++;
                    }
                }
                if (reglaObjetivo == "SOUT")
                {
                    if (!linea.Contains("("))
                    {
                        AgregarError(numLinea, "Falta (", "Sintáctico", "No cumple con SOUT");
                    }

                    if (!linea.Contains(")"))
                    {
                        AgregarError(numLinea, "Falta )", "Sintáctico", "No cumple con SOUT");
                    }

                    if (linea.Contains("(") && linea.Contains(")") && linea.IndexOf('(') > linea.LastIndexOf(')'))
                    {
                        AgregarError(numLinea, "()", "Sintáctico", "No cumple con SOUT");
                    }

                    string lineaSinLlave = linea.TrimEnd('}').Trim();
                    if (!lineaSinLlave.EndsWith(";"))
                    {
                        AgregarError(numLinea, "Falta ;", "Sintáctico", "No cumple con SOUT");
                    }
                }


                if (reglaObjetivo == "IFEL" || reglaObjetivo == "CLOS")
                {
                    if (!linea.EndsWith("{"))
                    {
                        AgregarError(numLinea, "Falta {", "Sintáctico", "No cumple con IFEL");
                        balanceLlaves++;
                    }
                }

                if (reglaObjetivo == "DESCONOCIDO" && linea != "}" && linea != "{")
                {
                    AgregarError(numLinea, linea, "Sintáctico", "Sentencia no reconocida.");
                }
            }

            if (listaErrores.Any())
            {
                dvgTablaErrores.DataSource = listaErrores;
                MessageBox.Show($"Se encontraron {listaErrores.Count} errores.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Código limpio.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private string IdentificarRegla(string linea)
        {
            linea = linea.Trim();
            if (linea.StartsWith("package")) return "DPACKAGE";
            if (linea.StartsWith("class")) return "CLASE";

            if (linea.StartsWith("public") || linea.StartsWith("private") || linea.StartsWith("protected"))
            {
                if (Regex.IsMatch(linea, $@"^{MOD}\s+{TYPE}\s+{ID}\s*;"))
                    return "D_GLOB";

                if (linea.Contains("class")) return "CLASE";
                if (linea.Contains("main")) return "MAIN";
                if (linea.Contains("(")) return "METODO";
                if (linea.Contains("=") || linea.EndsWith(";")) return "D_GLOB";
            }

            if (linea.StartsWith("return")) return "REE";
            if (linea.StartsWith("System.")) return "SOUT";
            if (linea.StartsWith("if")) return "IFEL";
            if (linea.StartsWith("else")) return "CLOS";

            if (Regex.IsMatch(linea, $@"^{ID}(\+\+|--)\s*;?")) return "INCDEC";

            if (linea.Contains("="))
            {
                string[] partes = linea.Split('=');
                string declaracion = partes[0].Trim();
                if (declaracion.Contains(" ") && !declaracion.Contains(".")) return "D_GLOB";
                return "ASIG";
            }

            string primeraPalabra = linea.Split(' ')[0];
            if (Regex.IsMatch(primeraPalabra, @"^[a-zA-Z_]")) return "D_GLOB";
            if (linea.StartsWith("}")) return "LLC";

            return "DESCONOCIDO";
        }

        private void AgregarError(int linea, string codigo, string tipo, string justificacion)
        {
            listaErrores.Add(new Errores { Linea = linea, Error = codigo, Tipo = tipo, Justificacion = justificacion });
        }
    }
}