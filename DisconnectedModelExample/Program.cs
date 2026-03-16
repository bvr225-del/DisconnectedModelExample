using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace DisconnectedModelExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*In Ado.net 2 types of models are there to communicate with database
1.conection oriented model=>(here conectionobject.open() and connectionobject.close() ,exceutescalar(),excutereader(),exceutenonQuery() methods used)
2.Disconnected oriented Model(Here Dataset and Fill() methods used)


//*In disconnected oriented model we don't use connectionobject.open() and connectionobject.close() methods
//connection open() and connection close() methods are not used in  disconnected oriented model.
//Here SqlDataAdapter will automatically open the connection and exceute the Query get the data and close the connection.it will perform by sqlDataAdapter automatically.
/* create objects in single line is good way */
            /*because it reduces the no of lines of code*/
            SqlConnection cn = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter adp = new SqlDataAdapter();//(this SqlDataAdapter class used in Disconnected model only) create object for this one
            DataSet ds = new DataSet();//DataSet is a Tempory memory location/temporary memory area.it stores datatables
            /* call properties */
            cn.ConnectionString = "data source=DESKTOP-S8CP3CH; integrated security=yes; initial catalog=departmentsandemployeesdatabase";
            cmd.CommandText = "select * from Employees";
            cmd.Connection = cn;//Assign the connection object here
            //********Thi line is used for assign the Query here
            adp.SelectCommand = cmd;//Assign the SqlCommand object to SqlDataAdapter   SelectCommand property here.

            /* call methods */
            //****SqlDataAdapter Having a Fill method ,it will excute the Query and Fill method assign the results to Dataset object.
            adp.Fill(ds);
            //DataSet is one conatiner .it holds datatable.
            //Dataset Datatable data we need to store in DataTables.like below.
            DataTable dt = ds.Tables[0];//First table data we are taking from DataSet.
            //**[index number]=>based on index number it will take the data.please check the index.
            // for singlerecord only taking purpose
            var singleRowData = dt.Rows[0];//here store the row data into one varaible.
            var employeeId = singleRowData["EmpID"];//read the each column data like this way.
            var employeeName = singleRowData["EmpName"];
            var salary = singleRowData["Salary"];
            Console.WriteLine(employeeId);
            Console.WriteLine(employeeName);
            Console.WriteLine(salary);
            //All records fetching and processing purpose use this below for loop.
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow drow = dt.Rows[i];

                object obj1, obj2, obj3;
                obj1 = drow["EmpID"];
                obj2 = drow["EmpName"];
                obj3 = drow["Salary"];

                int eid;
                string ename;
                decimal sal;

                eid = Convert.ToInt32(obj1);
                ename = Convert.ToString(obj2);
                sal = Convert.ToDecimal(obj3);

                Console.WriteLine(eid + ", " + ename + ", " + sal);
            }

            Console.ReadKey();


        }
    }
}
/* output:
 * 101
John Doe
55000
101, John Doe, 55000
102, Jane Smith, 65000
103, Michael Johnson, 75000
104, Sarah Davis, 45000
*/