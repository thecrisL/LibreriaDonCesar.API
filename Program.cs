app.UseDeveloperExceptionPage();

SqlCommand cmd = new SqlCommand("USP_GetAllProducts", connection);
cmd.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
var returnedValue = Convert.ToInt32(cmd.Parameters["@ReturnValue"].Value);