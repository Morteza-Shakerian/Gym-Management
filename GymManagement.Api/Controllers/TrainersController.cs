using GymManagement.Application;
using GymManagement.Domain;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Api.Controllers;

[Route("api/v1/trainers")]
public class TrainersController(PersonService<Trainer> s) : PersonController<Trainer>(s);