using _20231900147_Jose_Castillo_ExaU2.Models;
using System.Collections.Generic;

namespace _20231900147_Jose_Castillo_ExaU2.Repository
{
	public interface IPacienteRepository
	{
		List<Paciente> GetAll();
		Paciente GetById(int id);
		void Add(Paciente paciente);
		void Update(Paciente paciente);
		void Delete(int id);
	}
}