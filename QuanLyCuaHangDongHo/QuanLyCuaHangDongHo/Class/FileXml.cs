using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Xml;
using System.Xml.Xsl;
using System.Diagnostics;

namespace QuanLyCuaHangDongHo.Class
{
    class FileXml
    {
        string Conn = @"Data Source=TRUONG_HONG_ANH;Initial Catalog=QuanLyCuaHangDongHo;Integrated Security=True";

        public DataTable HienThi(string file)
        {
            DataTable dt = new DataTable();
            string FilePath = Application.StartupPath + "\\" + file;
            if (File.Exists(FilePath))
            {
                try
                {
                    dt.ReadXml(FilePath);
                }
                catch (Exception ex)
                {
                }
            }
            return dt;
        }
        public void InsertOrUpDateSQL(string sql)
        {
            SqlConnection con = new SqlConnection(Conn);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                con.Close();
            }
        }

        public void TaoXML(string bang)
        {
            SqlConnection con = new SqlConnection(Conn);
            try
            {
                con.Open();
                string sql = "Select * from " + bang;
                SqlDataAdapter ad = new SqlDataAdapter(sql, con);

                DataTable dt = new DataTable(bang);
                ad.Fill(dt);
                dt.WriteXml(Application.StartupPath + "\\" + bang + ".xml", XmlWriteMode.WriteSchema);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo XML bảng " + bang + ": " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        public void Them(string duongDan, string noiDung)
        {
            string filePath = Application.StartupPath + "\\" + duongDan;
            if (!File.Exists(filePath)) return;

            XmlDocument doc = new XmlDocument();
            doc.Load(filePath);
            XmlDocumentFragment docFrag = doc.CreateDocumentFragment();
            docFrag.InnerXml = noiDung;
            XmlNode currNode = doc.DocumentElement;
            currNode.AppendChild(docFrag);
            doc.Save(filePath);
        }

        public void Xoa(string duongDan, string tenBang, string xoaTheoTruong, string giaTriTruong)
        {
            string fileName = Application.StartupPath + "\\" + duongDan;
            XmlDocument doc = new XmlDocument();
            doc.Load(fileName);

            XmlNode nodeCu = doc.SelectSingleNode("NewDataSet/" + tenBang + "[" + xoaTheoTruong + "='" + giaTriTruong + "']");
            if (nodeCu != null)
            {
                doc.DocumentElement.RemoveChild(nodeCu);
                doc.Save(fileName);
            }
        }

        public void Sua(string duongDan, string tenBang, string suaTheoTruong, string giaTriTruong, string noiDung)
        {
            string fileName = Application.StartupPath + "\\" + duongDan;
            XmlDocument doc = new XmlDocument();
            doc.Load(fileName);
            XmlNode oldNode = doc.SelectSingleNode("NewDataSet/" + tenBang + "[" + suaTheoTruong + "='" + giaTriTruong + "']");
            if (oldNode != null)
            {
                XmlElement newNode = doc.CreateElement(tenBang);
                newNode.InnerXml = noiDung;
                doc.DocumentElement.ReplaceChild(newNode, oldNode);
                doc.Save(fileName);
            }
        }

        public string LayGiaTri(string duongDan, string truongA, string giaTriA, string truongB)
        {
            string giatriB = "";
            DataTable dt = HienThi(duongDan);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    if (dr[truongA].ToString().Trim().Equals(giaTriA))
                    {
                        giatriB = dr[truongB].ToString();
                        return giatriB;
                    }
                }
            }
            return giatriB;
        }

        public void TimKiemXSLT(string dataXml, string outHtml, string xsltFile)
        {
            try
            {
                string xsltPath = Application.StartupPath + "\\" + xsltFile + ".xslt";
                if (!File.Exists(xsltPath)) return;

                XslCompiledTransform xslt = new XslCompiledTransform();
                xslt.Load(xsltPath);

                string xmlPath = Application.StartupPath + "\\" + dataXml + ".xml";
                string htmlPath = Application.StartupPath + "\\" + outHtml + ".html";

                if (!File.Exists(xmlPath)) return;

                xslt.Transform(xmlPath, htmlPath);
                Process.Start(htmlPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất báo cáo: " + ex.Message);
            }
        }
    }
}