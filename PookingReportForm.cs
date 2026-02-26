using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tidal_ERP_System.Sales.Reports;

namespace MyClub
{
    public partial class PookingReportForm : DevExpress.XtraEditors.XtraForm
    {
        public PookingReportForm()
        {
            InitializeComponent();
        }

        private void PookingReportForm_Load(object sender, EventArgs e)
        {
            try
            {
                var dbContext = new MyClubDbContext();
                List<BookingModel> tablesList = new List<MyClub.BookingModel>();
                var tables = dbContext.Tables.Select(x => new { Id = x.Id, Number = x.Number }).ToList();
                gridLookUpEdit1.Properties.DataSource = tables;
                gridLookUpEdit1.Properties.ValueMember = "Id";
                gridLookUpEdit1.Properties.DisplayMember = "Number";
                gridLookUpEdit1.EditValue = 0;

                dateEdit1.EditValue = DateTime.Now;
                dateEdit2.EditValue = DateTime.Now;

       
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {                
                var dbContext = new MyClubDbContext();
                List<BookingModel> tablesList = new List<MyClub.BookingModel>();
                var tables = dbContext.Tables.ToList();
                var BookingTransactions = dbContext.BookingTransactions.ToList();
                var tableFilter = gridLookUpEdit1.EditValue;
                var fromFilter = dateEdit1.EditValue;
                var toFilter = dateEdit2.EditValue;

                if (tableFilter!=null && tableFilter!="")
                {
                    int tid=Convert.ToInt32(tableFilter);
                    if (tid>0)
                    {
                        BookingTransactions = BookingTransactions.Where(x => x.TableId == tid).ToList();
                    }
                   
                }
                if (fromFilter != null && fromFilter != "")
                {
                    var from = Convert.ToDateTime(fromFilter);
                    BookingTransactions = BookingTransactions.Where(x => x.FromTime.HasValue && x.FromTime.Value.Date >= from.Date).ToList();
                }
                if (toFilter != null && toFilter != "")
                {
                    var to = Convert.ToDateTime(toFilter);
                    BookingTransactions = BookingTransactions.Where(x => x.ToTime.HasValue && x.ToTime.Value.Date <= to.Date).ToList();
                }


                foreach (var t in BookingTransactions)
                {
                    var tbl = new BookingModel();
                    var table = tables.Where(x => x.Id == t.TableId).FirstOrDefault();
                    tbl.TableId = t.Id;
                    tbl.TableNumber = table.Number.Value;
                    tbl.TableType = MyClub.Helper.GetDescription((MyClub.Helper.TablesTypes)table.Type);
                    tbl.HourPrice = t.HourPrice.HasValue ? t.HourPrice.Value : 0;
                    tbl.FromTime = t.FromTime;
                    tbl.ToTime = t.ToTime;
                    tbl.Period = (decimal)(t.ToTime.Value - t.FromTime.Value).TotalHours;
                    tbl.TotalCoast = tbl.Period * tbl.HourPrice;
                    tbl.Day = t.FromTime;
                    tablesList.Add(tbl);
                }
                bookingModelBindingSource.DataSource = tablesList;
       
            }
            catch (Exception)
            {


            }
        }

        private void bbiSave_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                PookingReport r = new PookingReport();
                var dbContext = new MyClubDbContext();
                List<BookingModel> tablesList = new List<MyClub.BookingModel>();
                var tables = dbContext.Tables.ToList();
                var BookingTransactions = dbContext.BookingTransactions.ToList();

                var tableFilter = gridLookUpEdit1.EditValue;
                var fromFilter = dateEdit1.EditValue;
                var toFilter = dateEdit2.EditValue;

                if (tableFilter != null && tableFilter != "")
                {
                    int tid = Convert.ToInt32(tableFilter);
                    if (tid > 0)
                    {
                        BookingTransactions = BookingTransactions.Where(x => x.TableId == tid).ToList();
                    }

                }
                if (fromFilter != null && fromFilter != "")
                {
                    var from = Convert.ToDateTime(fromFilter);
                    BookingTransactions = BookingTransactions.Where(x => x.FromTime.HasValue && x.FromTime.Value.Date >= from.Date).ToList();
                }
                if (toFilter != null && toFilter != "")
                {
                    var to = Convert.ToDateTime(toFilter);
                    BookingTransactions = BookingTransactions.Where(x => x.ToTime.HasValue && x.ToTime.Value.Date <= to.Date).ToList();
                }

                foreach (var t in BookingTransactions)
                {
                    var tbl = new BookingModel();
                    var table = tables.Where(x => x.Id == t.TableId).FirstOrDefault();
                    tbl.TableId = t.Id;
                    tbl.TableNumber = table.Number.Value;
                    tbl.TableType = MyClub.Helper.GetDescription((MyClub.Helper.TablesTypes)table.Type);
                    tbl.HourPrice = t.HourPrice.HasValue ? t.HourPrice.Value : 0;
                    tbl.FromTime = t.FromTime;
                    tbl.ToTime = t.ToTime;
                    tbl.Period = (decimal)(t.ToTime.Value - t.FromTime.Value).TotalHours;
                    tbl.TotalCoast = tbl.Period * tbl.HourPrice;
                    tbl.Day = t.FromTime;
                    tablesList.Add(tbl);
                }
                r.Parameters["tableNumber"].Value = (int)tableFilter!=0?tableFilter:"الكل";
                r.Parameters["from"].Value = fromFilter;
                r.Parameters["to"].Value = toFilter;
                r.DataSource = tablesList;
                r.RequestParameters = false;
                DevExpress.XtraReports.UI.ReportPrintTool rptTool = new DevExpress.XtraReports.UI.ReportPrintTool(r);
                rptTool.AutoShowParametersPanel = false;
                rptTool.ShowPreviewDialog();
            }
            catch (Exception)
            {


            }
        }
    }
}
