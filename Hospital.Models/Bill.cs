namespace Hospital.Models
{
    public class Bill
    {
        public int Id { get; set; }
        public int BillNumber { get; set; }
        public ApplicationUser Patient { get; set; }
        public Insurance Insurance { get; set; }
        public int DoctorCharge { get; set; }
        public int MedicineCharge { get; set; }
        public int RoomCharge { get; set; }
        public int OperationCharge { get; set; }
        public int NoOfDays { get; set; }
        public int NursingCharge { get; set; }
        public int LabCharge { get; set; }
        public int Advance { get; set; }
        public int TotalBill { get; set; }
    }
}