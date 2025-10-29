using Microsoft.Data.SqlClient;

int empno = int.Parse(args[0]);
string ename = args[1];
int deptno = int.Parse(args[2]);
float sal = float.Parse(args[3]);
float comm = float.Parse(args[4]);

using var connection = new SqlConnection("Data Source=iitdac.met.edu;Database=Shop5;User Id=Dac5;Password=Dac5@1234;Trust Server Certificate=True");
connection.Open();
using var command = connection.CreateCommand();
command.Transaction = connection.BeginTransaction();
try
{
     command.CommandText = "SELECT COUNT(*) FROM EmpInfo WHERE empno = @empno";
            command.Parameters.AddWithValue("@empno", empno);

            int count = Convert.ToInt32(command.ExecuteScalar());
            if (count > 0)
            {
                Console.WriteLine($"!!!ERROR!! Employee with empno {empno} already exists. Insert aborted.");
                command.Transaction.Rollback();
                return;
            }
    command.CommandText = @"INSERT INTO EmpInfo (empno, ename, deptno, sal, comm) VALUES (@empno, @ename, @deptno, @sal, @comm)";
    command.Parameters.AddWithValue("@empno", empno);
    command.Parameters.AddWithValue("@ename", ename);
    command.Parameters.AddWithValue("@deptno", deptno);
    command.Parameters.AddWithValue("@sal", sal);
    command.Parameters.AddWithValue("@comm", comm);
    int rows = command.ExecuteNonQuery();
    command.Transaction.Commit();
    Console.WriteLine($"Employee record inserted successfully. Rows affected: {rows}");
}
catch(Exception ex)
{
     command.Transaction.Rollback();
     Console.WriteLine($" !!Insert failed!!: {ex.Message}");

}
