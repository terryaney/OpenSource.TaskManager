using System;
using System.Data;
using System.Data.SqlClient;

namespace BenefitTechnologyResources.GeneralTaskList
{
	/// <summary>
	/// Summary description for StatusItem.
	/// </summary>
	public class StatusItem
	{
		public readonly int StatusID = 0;
		public string Description = String.Empty;
		public string FontFlags = String.Empty;

		public StatusItem()
		{
		}

		public StatusItem(int StatusID, string Description, string FontFlags)
		{
			this.StatusID = StatusID;
			this.Description = Description;
			this.FontFlags = FontFlags;
		}

		public void Update(string ConnectionString)
		{
			using ( SqlConnection cn = new SqlConnection(ConnectionString) )
			{
				SqlCommand Command = new SqlCommand("TaskList_UpdateStatusType", cn);
				Command.CommandType = CommandType.StoredProcedure;

				Command.Parameters.Add("@StatusID", SqlDbType.BigInt).Value = this.StatusID;
				Command.Parameters.Add("@Description", SqlDbType.VarChar, 25).Value = this.Description;
				Command.Parameters.Add("@StatusFontFlags", SqlDbType.VarChar, 500).Value = this.FontFlags;

				cn.Open();
				Command.ExecuteNonQuery();
			}		
		}

		public static StatusItem GetStatusItem(int StatusID, string ConnectionString)
		{
			StatusItem ThisItem = new StatusItem();

			using ( SqlConnection cn = new SqlConnection(ConnectionString) )
			{
				SqlCommand Command = new SqlCommand("TaskList_GetStatusTypeByID", cn);
				Command.CommandType = CommandType.StoredProcedure;

				Command.Parameters.Add("@StatusID", SqlDbType.BigInt).Value = StatusID;

				cn.Open();
				SqlDataReader dr = Command.ExecuteReader(CommandBehavior.CloseConnection);
				if( dr.Read() )
				{
					ThisItem = new StatusItem(
						Convert.ToInt32(dr["StatusID"]),
						Convert.ToString(dr["Description"]),
						Convert.ToString(dr["FontFlags"]));
				}
				else
				{
					throw new Exception("Could not find a Status Type matching ID " + StatusID.ToString());
				}
			
				dr.Close();
			}
			return ThisItem;
		}

		public static int AddStatusItem(string Description, string FontFlags, string ConnectionString)
		{
			using ( SqlConnection cn = new SqlConnection(ConnectionString) )
			{
				SqlCommand Command = new SqlCommand("TaskList_AddStatusType", cn);
				Command.CommandType = CommandType.StoredProcedure;

				Command.Parameters.Add("@Description", SqlDbType.VarChar, 25).Value = Description;
				Command.Parameters.Add("@StatusFontFlags", SqlDbType.VarChar, 500).Value = FontFlags;
				SqlParameter RetVal = Command.Parameters.Add("@ReturnValue", SqlDbType.Int);
				RetVal.Direction = ParameterDirection.ReturnValue;

				cn.Open();
				Command.ExecuteNonQuery();
				return Convert.ToInt32(RetVal.Value);
			}
		}

		public static void DeleteStatusItem(int StatusID, string ConnectionString)
		{
			using ( SqlConnection cn = new SqlConnection(ConnectionString) )
			{
				SqlCommand Command = new SqlCommand("TaskList_DeleteStatusType", cn);
				Command.CommandType = CommandType.StoredProcedure;

				Command.Parameters.Add("@StatusID", SqlDbType.BigInt).Value = StatusID;

				cn.Open();
				Command.ExecuteNonQuery();
			}		
		}
	}
}
