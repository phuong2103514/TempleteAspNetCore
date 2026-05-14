using System.ComponentModel.DataAnnotations;

namespace Pratice.DTO
{
    public class AppointmentRequest
    {
        [Required(ErrorMessage = "Tên bệnh nhân không được để trống")]
        [StringLength(100, ErrorMessage = "Tên bệnh nhân tối đa 100 ký tự")]
        public string PatientName { get; set; }

        [Required(ErrorMessage = "Tên bác sĩ không được để trống")]
        [StringLength(100, ErrorMessage = "Tên bác sĩ tối đa 100 ký tự")]
        public string DoctorName { get; set; }

        [Required(ErrorMessage = "Ngày hẹn không được để trống")]
        public DateTime AppointmentDate { get; set; }

        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        [RegularExpression(@"^0(3|5|7|8|9)\d{8}$", ErrorMessage = "Số điện thoại không hợp lệ (phải gồm 10 chữ số và bắt đầu bằng 03, 05, 07, 08 hoặc 09)")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Trạng thái không được để trống")]
        [StringLength(50, ErrorMessage = "Trạng thái tối đa 50 ký tự")]
        public string Status { get; set; }

        [Required(ErrorMessage = "Ngày tạo không được để trống")]
        public DateTime CreatedAt { get; set; }
    }
}
