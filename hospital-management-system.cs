enum Specialization { Surgery, Pediatrics, Psychiatry }
enum AvailabilitySchedule { Sunday, Monday, Tuesday, Wednesday, Thursday, Friday, Saturday }
class Doctor
{
    private string _name;
    private Specialization _specialization;
    private List<AvailabilitySchedule> _availabilitySchedule;

    Doctor(string name, Specialization specialization, List<AvailabilitySchedule> availabilitySchedule)
    {
        _name = name;
        _specialization = specialization;
        _availabilitySchedule = availabilitySchedule;
    }

}