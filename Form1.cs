using System.Data;
using System.Text.RegularExpressions;
using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;


namespace CompilerPhase1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string inputString = textBox1.Text;

       
            string keywords = @"\b(num|text|check|otherwise|until|repeat|if|then|read|write)\b";
            string identifiers = @"\b[a-zA-Z][a-zA-Z0-9]*\b";
            string numbers = @"\b[0-9]+\b";
            string operators = @":=|==|[+\-*/<>]";
            string symbols = @"[;(){}]";

           
            string masterPattern = $"{keywords}|{identifiers}|{numbers}|{operators}|{symbols}";

            
            DataTable dt = new DataTable();
            dt.Columns.Add("Lexeme");
            dt.Columns.Add("Token Type");

           
            MatchCollection matches = Regex.Matches(inputString, masterPattern);

            
            foreach (Match m in matches)
            {
                string lex = m.Value;
                string type = "";

                
                if (Regex.IsMatch(lex, keywords))
                    type = "Keyword";
                else if (Regex.IsMatch(lex, numbers))
                    type = "Number";
                else if (Regex.IsMatch(lex, identifiers))
                    type = "Identifier";

           
                else if (lex == ":=") type = "Assignment_Op";
                else if (lex == "==") type = "Equal_Op";
                else if (lex == "+") type = "Plus_Op";
                else if (lex == "-") type = "Minus_Op";
                else if (lex == ">") type = "Greater_Than_Op";
                else if (lex == "<") type = "Less_Than_Op";

               
                else if (lex == ";") type = "Semicolon";
                else if (lex == "(") type = "Left_Paren";
                else if (lex == ")") type = "Right_Paren";
                else if (lex == "{") type = "Left_Brace";
                else if (lex == "}") type = "Right_Brace";
                else type = "Unknown";

                dt.Rows.Add(lex, type);
            }
            dataGridView1.DataSource = dt;
        }
    }
}
