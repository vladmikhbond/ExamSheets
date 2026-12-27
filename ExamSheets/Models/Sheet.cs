using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Spire.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Fields;

namespace ExamSheets.Models
{
    public class Sheet
    {
        const string Z = " зарах", NZ = "незарах";
        const string M2 = "незадов", M3 = " задов", M4 = " добре", M5 = " відм";

        readonly Document _document;

        List<Table> _tables; // три велики таблиці з документу
        List<TableRow> _tableRows;  // рядки двох перших таблиц
        Dictionary<string, string> _marks;
        readonly string _path;
        readonly string _date;
        readonly bool _isExam;

        public string OutputPath =>
            Path.ChangeExtension(_path, "FILLED.doc");

        public Sheet(string path, string date, bool isExam)
        {
            _document = new Document(path);
            ExtractTables();
            _path = path;
            _date = date;
            _isExam = isExam;
        }

        public void LoadMarks(string path)
        {
            string[] ss;
            if (File.Exists(path))
            {
                ss = File.ReadAllLines(path);
            }
            else
            {
                ss = path.Split('\n').Select(s => s.Trim()).ToArray();
            }

            _marks = ss.Select(s => Helper(s))
                .ToDictionary(t => t.Item1, t => t.Item2);

            // "Шаламов Сергій Артемович\t ... \t79" => ("Шаламов", "79")
            (string, string) Helper(string s)
            {
                string[] ar = s.Split('\t', ' ');
                string surname = ar[0].Trim();
                string mark = ar[ar.Length - 1].Trim();
                if (mark == "0")
                    mark = "1";
                return (surname, mark);
            }
        }

      // _tables[0], _tables[1] - таблиці оцінок
      // _tables[2] - таблиця резюме
      void ExtractTables()
        {
            // [0], [1], [2]
            _tables = _document
                .GetChildNodes(DocumentObjectType.Table, true)
                .Cast<Table>()
                .Where(table => table.Rows.Count > 5)
                .ToList();

            _tableRows = _tables[0].Rows.Cast<TableRow>()
                .Concat( _tables[1].Rows.Cast<TableRow>())
                .ToList();
      }

        string GetFullName(int r)
        {
            string[] items = _tableRows[r].Cells[1].Paragraphs[0].Items
                .Cast<TextRange>()
                .Select(t => t.Text)
                .ToArray();
            return string.Join("", items);
        }

        (string, string, string) Get3marks(string surname)
        {
            int[] ns = { 1, 35, 60, 66, 75, 90, 96, 100 };
            string[] a = { "F", "FX", "E", "D", "C", "B", "A", "A" };
            string[] vidm = { M2, M2, M3, M3, M4, M5, M5, M5 };
            string[] zarah = { NZ, NZ, Z, Z, Z, Z, Z, Z };

            if (_marks.ContainsKey(surname))
            {
                int m = Convert.ToInt32(_marks[surname]);
                int i = ns.TakeWhile(n => n <= m).Count() - 1;
                if (i >= 0)
                {
                    var s = _isExam ? vidm[i] : zarah[i];
                    return (s, " " + _marks[surname], " " + a[i]);
                }
            }

            return ("", "", "");
        }

        Paragraph ParInCell(int ir, int ic) =>
            _tableRows[ir].Cells[ic].Paragraphs[0];

        string GetText(Table t, int ir, int ic) =>
            t.Rows[ir].Cells[ic].Paragraphs[0].Text;

        void SetText(Table t, int ir, int ic, string s) =>
            t.Rows[ir].Cells[ic].Paragraphs[0].Text = s;

      public string WriteMarks()
        {
        
            string message = "";
            var marks = new List<string>();
            for (int i = 0; i < _tableRows.Count; i++)
            {
                string fullName = GetFullName(i);
                string surname = fullName.Split(' ')[0];
                var (vidm, _90, a) = Get3marks(surname);
                if (!string.IsNullOrEmpty(a))
                {
                    ParInCell(i, 3).Text = vidm;
                    ParInCell(i, 4).Text = _90;
                    ParInCell(i, 5).Text = a;
                    ParInCell(i, 6).Text = " " + _date;
                    marks.Add(vidm);
                }
            }

            WriteSummary(marks);
            _document.SaveToFile(OutputPath, FileFormat.Doc);
            return message;
        }

        void WriteSummary(List<string> marks)
        {
            Table t = _tables[2];
            //Не з'явилося 	 1
            //Відмінно	       2
            //Добре	          3
            //Задовільно	    4
            //Незадовільно	    5
            // 	             
            //Зараховано	    7
            //Незараховано	    8
            if (_isExam)
            {
                int m2 = marks.Count(x => x == M2);
                int m3 = marks.Count(x => x == M3);
                int m4 = marks.Count(x => x == M4);
                int m5 = marks.Count(x => x == M5);

                t.Rows[2].Cells[5].FirstParagraph.Text = m5.ToString();
                t.Rows[3].Cells[4].FirstParagraph.Text = m4.ToString();
                t.Rows[4].Cells[4].FirstParagraph.Text = m3.ToString();
                t.Rows[5].Cells[3].FirstParagraph.Text = m2.ToString();
            }
            else
            {
                int z = marks.Count(x => x == Z);
                int nz = marks.Count(x => x == NZ);
                t.Rows[7].Cells[5].FirstParagraph.Text = z.ToString();
                t.Rows[8].Cells[5].FirstParagraph.Text = nz.ToString();
            }
        }
    }
}



