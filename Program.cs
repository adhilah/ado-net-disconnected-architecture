using System;
using System.Data;
using Microsoft.Data.SqlClient;

class program
{
    static void Main()
    {
        string connstr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=studentDB;Integrated Security=True";
        using (SqlConnection conn = new SqlConnection(connstr))
        {
            conn.Open();

            //create DataAdapter and Fill DataSet
            SqlDataAdapter adapter = new SqlDataAdapter("select * from Student",conn);
            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

            DataSet ds = new DataSet();
            adapter.Fill(ds, "Student");

            //Mofidy data 
            if (ds.Tables["Student"].Rows.Count > 0)
            {
                ds.Tables["Student"].Rows[0]["Age"] = 30;
            }

            //update chnages
            adapter.Update(ds, "Student");
            Console.WriteLine("\nData updated in database");

            //filter
            DataView view = new DataView(ds.Tables["Student"]);
            view.RowFilter = "Age=30";

            Console.WriteLine("\nFilter Data: ");
            foreach(DataRowView row in view)
            {
                Console.WriteLine($"{row["Id"]} - {row["FName"]} {row["LName"]} {row["Id"]}, Age:{row["Age"]}");
            }

        }
    }

    //
    static void Display(DataTable table)
    {
        foreach(DataRow row in table.Rows)
        {
            Console.WriteLine($"{row["StudentID"]} - {row["FirstName"]} {row["LastName"]}, Age: {row["Age"]}");
        }
    }
 
}