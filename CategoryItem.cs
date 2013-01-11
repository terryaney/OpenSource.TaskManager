using System;
using System.Data;
using System.Data.SqlClient;

namespace BenefitTechnologyResources.GeneralTaskList
{
	/// <summary>
	/// Summary description for CategoryItem.
	/// </summary>
	public class CategoryItem
	{
		public readonly int CategoryID = 0;
		public string Description = String.Empty;
		public string IconUrl = String.Empty;

		public CategoryItem()
		{
		}

		public CategoryItem(int CategoryID, string Description, string IconUrl)
		{
			this.CategoryID = CategoryID;
			this.Description = Description;
			this.IconUrl = IconUrl;
		}

		public void Update(string ConnectionString)
		{
			using ( SqlConnection cn = new SqlConnection(ConnectionString) )
			{
				SqlCommand Command = new SqlCommand("TaskList_UpdateCategory", cn);
				Command.CommandType = CommandType.StoredProcedure;

				Command.Parameters.Add("@CategoryID", SqlDbType.BigInt).Value = this.CategoryID;
				Command.Parameters.Add("@Description", SqlDbType.VarChar, 25).Value = this.Description;
				Command.Parameters.Add("@IconUrl", SqlDbType.VarChar, 500).Value = this.IconUrl;

				cn.Open();
				Command.ExecuteNonQuery();
			}		
		}

		public static CategoryItem GetCategoryItem(int CategoryID, string ConnectionString)
		{
			CategoryItem ThisItem = new CategoryItem();

			using ( SqlConnection cn = new SqlConnection(ConnectionString) )
			{
				SqlCommand Command = new SqlCommand("TaskList_GetCategoryByID", cn);
				Command.CommandType = CommandType.StoredProcedure;

				Command.Parameters.Add("@CategoryID", SqlDbType.BigInt).Value = CategoryID;

				cn.Open();
				SqlDataReader dr = Command.ExecuteReader(CommandBehavior.CloseConnection);
				if( dr.Read() )
				{
					ThisItem = new CategoryItem(
						Convert.ToInt32(dr["CategoryID"]),
						Convert.ToString(dr["Description"]),
						Convert.ToString(dr["IconUrl"])
						);
				}
				else
				{
					throw new Exception("Could not find a Category matching ID " + CategoryID.ToString());
				}
			
				dr.Close();

				return ThisItem;
			}
		}

		public static int AddCategoryItem(string Description, string IconUrl, string ConnectionString)
		{
			using ( SqlConnection cn = new SqlConnection(ConnectionString) )
			{
				SqlCommand Command = new SqlCommand("TaskList_AddCategory", cn);
				Command.CommandType = CommandType.StoredProcedure;

				Command.Parameters.Add("@Description", SqlDbType.VarChar, 25).Value = Description;
				Command.Parameters.Add("@IconUrl", SqlDbType.VarChar, 500).Value = IconUrl;
				SqlParameter RetVal = Command.Parameters.Add("@ReturnValue", SqlDbType.Int);
				RetVal.Direction = ParameterDirection.ReturnValue;

				cn.Open();
				Command.ExecuteNonQuery();
				return Convert.ToInt32(RetVal.Value);
			}
		}

		public static void DeleteCategoryItem(int CategoryID, string ConnectionString)
		{
			using ( SqlConnection cn = new SqlConnection(ConnectionString) )
			{
				SqlCommand Command = new SqlCommand("TaskList_DeleteCategory", cn);
				Command.CommandType = CommandType.StoredProcedure;

				Command.Parameters.Add("@CategoryID", SqlDbType.BigInt).Value = CategoryID;

				cn.Open();
				Command.ExecuteNonQuery();
			}		
		}
	}
}
