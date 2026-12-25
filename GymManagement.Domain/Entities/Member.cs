namespace GymManagement.Domain;

public class Member : Person
{
    public long TrainerId { get; private set; }

    public void AssignTrainer(long trainerId) => TrainerId = trainerId;
}
