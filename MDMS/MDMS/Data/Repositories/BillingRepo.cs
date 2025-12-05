using MDMS.Data;
using MDMS.Data.Repository;
using MDMS.Models;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MDMS.Repository
{
    public class BillingRepo : IBilling
    {
        public readonly MdmsContext mdmsContext;

        public BillingRepo(MdmsContext _mdmsContext)
        {
            mdmsContext = _mdmsContext;
        }


        public async Task<IEnumerable<Billing>> GetAllAsync()
        {
            var BillingData = await mdmsContext.Billings.ToListAsync();
            return BillingData;
        }

        public async Task<IEnumerable<Billing>> GetAllBillsAsync(long ConsumerId)
        {
            var BillingData = await mdmsContext.Billings
                .Where(cmd => cmd.ConsumerId == ConsumerId).ToListAsync();
            return BillingData;
        }

        public async Task<IEnumerable<Billing>> GetByMeterSerialNoAsync(string MeterSerialNo, long ConsumerId)
        {
            var BillingDataByMeterSerialNo = await mdmsContext.Billings
                .Where(cmd => cmd.ConsumerId == ConsumerId && cmd.MeterSerialNo == MeterSerialNo)
                .ToListAsync();
            return BillingDataByMeterSerialNo;
        }

        public async Task<IEnumerable<Billing>> GetByMonthAsync(string Date, long ConsumerId)
        {
            var BillingDataByDate = await mdmsContext.Billings
               .Where(cmd => cmd.ConsumerId == ConsumerId && cmd.BillingMonth == Date)
               .ToListAsync();
            return BillingDataByDate;
        }



        public async Task<IEnumerable<Billing>> GetByMeterSerialNoAndMonthAsync(string MeterSerialNo, string Date, long ConsumerId)
        {
            int currentYear = DateTime.Now.Year;
            string targetMonth = Date.PadLeft(2, '0');
            string targetBillingMonth = $"{currentYear}-{targetMonth}";

            // First, check if the selected bill exists and is Paid
            var selectedBill = await mdmsContext.Billings
                .FirstOrDefaultAsync(b => b.ConsumerId == ConsumerId &&
                                         b.MeterSerialNo == MeterSerialNo &&
                                         b.BillingMonth == targetBillingMonth);

            // If the selected bill exists and is Paid, return only that bill
            if (selectedBill != null && selectedBill.Status == "Paid")
            {
                return new List<Billing> { selectedBill };
            }

            // Otherwise, return all bills (current month + previous pending)
            var billingData = await mdmsContext.Billings
                .Where(b => b.ConsumerId == ConsumerId &&
                           b.MeterSerialNo == MeterSerialNo &&
                           (b.BillingMonth == targetBillingMonth ||
                            (b.BillingMonth.CompareTo(targetBillingMonth) < 0 && b.Status == "Pending")))
                .OrderBy(b => b.BillingMonth)
                .ToListAsync();

            return billingData;
        }







        //public async Task<bool> UpdateMeterSerialNoAndMonthAsync(string MeterSerialNo, string Date, long ConsumerId)
        //{
        //    // Extract year and month from the input Date (format: "2025-10")
        //    if (!Date.Contains('-'))
        //    {
        //        return false;
        //    }

        //    var parts = Date.Split('-');
        //    if (parts.Length != 2)
        //    {
        //        return false;
        //    }

        //    int targetYear, targetMonth;
        //    if (!int.TryParse(parts[0], out targetYear) || !int.TryParse(parts[1], out targetMonth))
        //    {
        //        return false;
        //    }

        //    // Get all bills for this consumer and meter
        //    var billingData = await mdmsContext.Billings
        //        .Where(b => b.ConsumerId == ConsumerId &&
        //                   b.MeterSerialNo == MeterSerialNo)
        //        .OrderBy(b => b.BillingMonth)
        //        .ToListAsync();

        //    if (billingData == null || !billingData.Any())
        //    {
        //        return false;
        //    }

        //    // Filter bills that should be marked as Paid:
        //    // 1. The target bill itself (exact match)
        //    // 2. All previous pending bills (based on year-month comparison)
        //    var billsToUpdate = new List<Billing>();

        //    foreach (var bill in billingData)
        //    {
        //        // Parse the bill's billing month
        //        if (bill.BillingMonth.Contains('-'))
        //        {
        //            var billParts = bill.BillingMonth.Split('-');
        //            if (billParts.Length == 2 &&
        //                int.TryParse(billParts[0], out int billYear) &&
        //                int.TryParse(billParts[1], out int billMonth))
        //            {
        //                // Check if this bill should be marked as Paid
        //                bool shouldMarkAsPaid = false;

        //                // Case 1: Exact match for the target bill
        //                if (billYear == targetYear && billMonth == targetMonth)
        //                {
        //                    shouldMarkAsPaid = true;
        //                }
        //                // Case 2: Previous pending bills (based on year-month comparison)
        //                else if (bill.Status == "Pending")
        //                {
        //                    // Compare year-month: if bill is earlier than target, mark as paid
        //                    if (billYear < targetYear || (billYear == targetYear && billMonth < targetMonth))
        //                    {
        //                        shouldMarkAsPaid = true;
        //                    }
        //                }

        //                if (shouldMarkAsPaid)
        //                {
        //                    billsToUpdate.Add(bill);
        //                }
        //            }
        //        }
        //    }

        //    if (!billsToUpdate.Any())
        //    {
        //        return false;
        //    }

        //    // Update all selected bills to "Paid"
        //    foreach (var bill in billsToUpdate)
        //    {
        //        bill.Status = "Paid";
        //    }

        //    await mdmsContext.SaveChangesAsync();
        //    return true;
        //}






        public async Task<bool> UpdateMeterSerialNoAndMonthAsync(string MeterSerialNo, string Date, long ConsumerId)
        {
            // Extract year and month from the input Date (format: "2025-10")
            if (!Date.Contains('-'))
            {
                return false;
            }

            var parts = Date.Split('-');
            if (parts.Length != 2)
            {
                return false;
            }

            int targetYear, targetMonth;
            if (!int.TryParse(parts[0], out targetYear) || !int.TryParse(parts[1], out targetMonth))
            {
                return false;
            }

            // Get all bills for this consumer and meter
            var billingData = await mdmsContext.Billings
                .Where(b => b.ConsumerId == ConsumerId &&
                           b.MeterSerialNo == MeterSerialNo)
                .OrderBy(b => b.BillingMonth)
                .ToListAsync();

            if (billingData == null || !billingData.Any())
            {
                return false;
            }

            // Filter bills that should be marked as Paid:
            // 1. The target bill itself (exact match)
            // 2. All previous pending bills (based on year-month comparison)
            var billsToUpdate = new List<Billing>();
            var currentDate = DateOnly.FromDateTime(DateTime.Now); // Get current date as DateOnly

            foreach (var bill in billingData)
            {
                // Parse the bill's billing month
                if (bill.BillingMonth.Contains('-'))
                {
                    var billParts = bill.BillingMonth.Split('-');
                    if (billParts.Length == 2 &&
                        int.TryParse(billParts[0], out int billYear) &&
                        int.TryParse(billParts[1], out int billMonth))
                    {
                        // Check if this bill should be marked as Paid
                        bool shouldMarkAsPaid = false;

                        // Case 1: Exact match for the target bill
                        if (billYear == targetYear && billMonth == targetMonth)
                        {
                            shouldMarkAsPaid = true;
                        }
                        // Case 2: Previous pending bills (based on year-month comparison)
                        else if (bill.Status == "Pending")
                        {
                            // Compare year-month: if bill is earlier than target, mark as paid
                            if (billYear < targetYear || (billYear == targetYear && billMonth < targetMonth))
                            {
                                shouldMarkAsPaid = true;
                            }
                        }

                        if (shouldMarkAsPaid)
                        {
                            billsToUpdate.Add(bill);
                        }
                    }
                }
            }

            if (!billsToUpdate.Any())
            {
                return false;
            }

            // Update all selected bills to "Paid" and set PaidDate to current date
            foreach (var bill in billsToUpdate)
            {
                bill.Status = "Paid";
                bill.PaidDate = currentDate; // Set PaidDate to current date
            }

            await mdmsContext.SaveChangesAsync();
            return true;
        }
    }
}
