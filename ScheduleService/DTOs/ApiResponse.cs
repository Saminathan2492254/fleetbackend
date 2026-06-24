namespace ScheduleService.DTOs
{
    public class ApiResponse<T>
    {
        public object Result { get; set; }

        public T Value { get; set; }
    }
}
