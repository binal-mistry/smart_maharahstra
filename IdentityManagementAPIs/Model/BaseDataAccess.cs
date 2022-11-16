//using Microsoft.Practices.EnterpriseLibrary.Data;
//using Npgsql;
//using NpgsqlTypes;
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.Common;
//using System.Linq;
//using System.Threading.Tasks;

//namespace IdentityManagementAPIs.Model
//{
//    public class BaseDataAccess : Database
//    {

//        public BaseDataAccess() : base(DefaultConnection.connectionString, Npgsql.NpgsqlFactory.Instance)
//        //string connection = DefaultConnection.connectionString
//        //  public BaseDataAccess() : base(DefaultConnection.DDefaultConnection(), Npgsql.NpgsqlFactory.Instance)
//        {

//        }

//        #region Public Methods

//        /// <summary>
//        /// Executes the command as part of the transaction and returns the results in a new System.Data.DataSet.
//        /// </summary>
//        /// <param name="command">the command to execute </param>
//        /// <param name="commandType">CommandType Text/StoreProcedure/TableDirect</param>
//        /// <returns>DataSet</returns>
//        public DataSet ExecuteDataSet(DbCommand command, CommandType commandType)
//        {
//            command.CommandType = commandType;
//            return this.ExecuteDataSet(command);
//        }

//        /// <summary>
//        /// Executes the command as part of the transaction and returns the results in a new System.Data.DataSet.
//        /// </summary>
//        /// <param name="command">the command to execute</param>
//        /// <param name="transaction">The System.Data.IDbTransaction to execute the command within.</param>
//        /// <param name="commandType">CommandType Text/StoreProcedure/TableDirect</param>
//        /// <returns>DataSet</returns>
//        public DataSet ExecuteDataSet(DbCommand command, DbTransaction transaction, CommandType commandType)
//        {
//            command.CommandType = commandType;
//            return this.ExecuteDataSet(command, transaction);
//        }

//        /// <summary>
//        /// Executes the command and returns the number of rows affected.
//        /// </summary>
//        /// <param name="command">the command to execute </param>
//        /// <param name="commandType">CommandType Text/StoreProcedure/TableDirect</param>
//        /// <returns>int</returns>
//        /// 
//        public int ExecuteNonQuery(DbCommand command, CommandType commandType)
//        {
//            command.CommandType = commandType;
//            return this.ExecuteNonQuery(command);
//        }

//        /// <summary>
//        /// Executes the command and returns the number of rows affected.
//        /// </summary>
//        /// <param name="command">the command to execute </param>
//        /// <param name="transaction">The System.Data.IDbTransaction to execute the command within.</param>
//        /// <param name="commandType">CommandType Text/StoreProcedure/TableDirect</param>
//        /// <returns>int</returns>
//        /// 
//        public int ExecuteNonQuery(DbCommand command, DbTransaction transaction, CommandType commandType)
//        {
//            command.CommandType = commandType;
//            return this.ExecuteNonQuery(command, transaction);
//        }

//        /// <summary>
//        /// Executes the command and returns an System.Data.IDataReader through which
//        /// the result can be read.  It is the responsibility of the caller to close
//        /// the reader when finished.
//        /// </summary>
//        /// <param name="command">The command that contains the query to execute.</param>
//        /// <param name="commandType">CommandType Text/StoreProcedure/TableDirect</param>
//        /// <returns></returns>
//        public IDataReader ExecuteReader(DbCommand command, CommandType commandType)
//        {
//            command.CommandType = commandType;
//            return this.ExecuteReader(command);
//        }

//        /// <summary>
//        /// Executes the command and returns an System.Data.IDataReader through which
//        /// the result can be read.  It is the responsibility of the caller to close
//        /// the reader when finished.
//        /// </summary>
//        /// <param name="command">The command that contains the query to execute.</param>
//        /// <param name="transaction"> The System.Data.IDbTransaction to execute the command within.</param>
//        /// <param name="commandType">CommandType Text/StoreProcedure/TableDirect</param>
//        /// <returns></returns>
//        public IDataReader ExecuteReader(DbCommand command, DbTransaction transaction, CommandType commandType)
//        {
//            command.CommandType = commandType;
//            return this.ExecuteReader(command, transaction);
//        }

//        /// <summary>
//        /// Executes the command and returns the first column of the first row in the
//        ///     result set returned by the query. Extra columns or rows are ignored.
//        /// </summary>
//        /// <param name="command">The command that contains the query to execute.</param>
//        /// <param name="commandType">CommandType Text/StoreProcedure/TableDirect</param>
//        /// <returns></returns>
//        public object ExecuteScalar(DbCommand command, CommandType commandType)
//        {
//            command.CommandType = commandType;
//            return this.ExecuteScalar(command);
//        }

//        /// <summary>
//        /// Executes the command and returns the first column of the first row in the
//        ///     result set returned by the query. Extra columns or rows are ignored. 
//        /// </summary>
//        /// <param name="command">The command that contains the query to execute.</param>
//        /// <param name="transaction">The System.Data.IDbTransaction to execute the command within.</param>
//        /// <param name="commandType">CommandType Text/StoreProcedure/TableDirect</param>
//        /// <returns></returns>
//        public object ExecuteScalar(DbCommand command, DbTransaction transaction, CommandType commandType)
//        {
//            command.CommandType = commandType;
//            return this.ExecuteScalar(command, transaction);
//        }

//        /// <summary>
//        /// Executes the command and adds a new System.Data.DataTable to the existing
//        /// System.Data.DataSet.
//        /// </summary>
//        /// <param name="command">The System.Data.Common.DbCommand to execute.</param>
//        /// <param name="dataSet">The System.Data.DataSet to load.</param>
//        /// <param name="tableName">The name for the new System.Data.DataTable to add to the System.Data.DataSet.</param>
//        /// <param name="commandType">CommandType Text/StoreProcedure/TableDirect</param>
//        public void LoadDataSet(DbCommand command, DataSet dataSet, string tableName, CommandType commandType)
//        {
//            command.CommandType = commandType;
//            this.LoadDataSet(command, dataSet, tableName);
//        }

//        /// <summary>
//        /// Executes the command and adds a new System.Data.DataTable to the existing
//        /// System.Data.DataSet.
//        /// </summary>
//        /// <param name="command">The System.Data.Common.DbCommand to execute.</param>
//        /// <param name="dataSet">The System.Data.DataSet to load.</param>
//        /// <param name="tableName">An array of table name mappings for the System.Data.DataSet.</param>
//        /// <param name="commandType">CommandType Text/StoreProcedure/TableDirect</param>
//        public void LoadDataSet(DbCommand command, DataSet dataSet, string[] tableName, CommandType commandType)
//        {
//            command.CommandType = commandType;
//            this.LoadDataSet(command, dataSet, tableName);
//        }

//        /// <summary>
//        ///Executes the command within the given transaction and adds a new System.Data.DataTable
//        ///     to the existing System.Data.DataSet.
//        /// </summary>
//        /// <param name="command">The System.Data.Common.DbCommand to execute.</param>
//        /// <param name="dataSet">The System.Data.DataSet to load.</param>
//        /// <param name="tableName">The name for the new System.Data.DataTable to add to the System.Data.DataSet.</param>
//        /// <param name="transaction">The System.Data.IDbTransaction to execute the command within.</param>
//        /// <param name="commandType">CommandType Text/StoreProcedure/TableDirect</param>
//        public void LoadDataSet(DbCommand command, DataSet dataSet, string tableName, DbTransaction transaction, CommandType commandType)
//        {
//            command.CommandType = commandType;
//            this.LoadDataSet(command, dataSet, tableName, transaction);
//        }

//        /// <summary>
//        /// Executes the command within the given transaction and adds a new System.Data.DataTable
//        /// to the existing System.Data.DataSet.
//        /// </summary>
//        /// <param name="command">The System.Data.Common.DbCommand to execute.</param>
//        /// <param name="dataSet">The System.Data.DataSet to load.</param>
//        /// <param name="tableName">The name for the new System.Data.DataTable to add to the System.Data.DataSet.</param>
//        /// <param name="transaction">An array of table name mappings for the System.Data.DataSet.</param>
//        /// <param name="commandType">CommandType Text/StoreProcedure/TableDirect</param>
//        public void LoadDataSet(DbCommand command, DataSet dataSet, string[] tableName, DbTransaction transaction, CommandType commandType)
//        {
//            command.CommandType = commandType;
//            this.LoadDataSet(command, dataSet, tableName, transaction);
//        }

//        /// <summary>
//        /// Adds a new In <see cref="DbParameter"/> object to the given
//        /// <paramref name="command"/>.
//        /// </summary>
//        /// <param name="command">The command to add the in parameter.</param>
//        /// <param name="name">The name of the parameter.</param>
//        /// <param name="dbType">One of the <see cref="NpgsqlDbType"/>
//        /// values.</param>
//        /// <remarks>
//        /// This version of the method is used when you can have the same
//        /// parameter object multiple times with different values.
//        /// </remarks>

//        public void AddInParameter(DbCommand command, string name, NpgsqlDbType dbType)
//        {
//            this.AddParameter(command, name, dbType, ParameterDirection.Input, String.Empty, DataRowVersion.Default, null);
//        }

//        /// <summary>
//        /// Adds a new In <see cref="DbParameter"/> object to the given
//        /// <paramref name="command"/>.
//        /// </summary>
//        /// <param name="command">The commmand to add the parameter.</param>
//        /// <param name="name">The name of the parameter.</param>
//        /// <param name="dbType">One of the <see cref="NpgsqlDbType"/>
//        /// values.</param>
//        /// <param name="value">The value of the parameter.</param>

//        public void AddInParameter(DbCommand command, string name, NpgsqlDbType dbType, object value)
//        {
//            AddParameter(command, name, dbType, ParameterDirection.Input, String.Empty, DataRowVersion.Default, value);
//        }

//        /// <summary>
//        /// Adds a new In <see cref="DbParameter"/> object to the given
//        /// <paramref name="command"/>.
//        /// </summary>
//        /// <param name="command">The command to add the parameter.</param>
//        /// <param name="name">The name of the parameter.</param>
//        /// <param name="dbType">One of the <see cref="NpgsqlDbType"/>
//        /// values.</param>
//        /// <param name="sourceColumn">The name of the source column
//        /// mapped to the DataSet and used for loading or returning the value.</param>
//        /// <param name="sourceVersion">One of the
//        /// <see cref="DataRowVersion"/> values.</param>

//        public void AddInParameter(DbCommand command, string name, NpgsqlDbType dbType, string sourceColumn, DataRowVersion sourceVersion)
//        {
//            this.AddParameter(command, name, dbType, 0, ParameterDirection.Input, true, 0, 0, sourceColumn, sourceVersion, null);
//        }

//        /// <summary>
//        /// Adds a new Out <see cref="DbParameter"/> object to the given
//        /// <paramref name="command"/>.
//        /// </summary>
//        /// <param name="command">The command to add the out parameter.</param>
//        /// <param name="name">The name of the parameter.</param>
//        /// <param name="dbType">One of the <see cref="NpgsqlDbType"/>
//        /// values.</param>
//        /// <param name="size">The maximum size of the data within the
//        /// column.</param>

//        public void AddOutParameter(DbCommand command, string name, NpgsqlDbType dbType, int size)
//        {
//            this.AddParameter(command, name, dbType, size, ParameterDirection.Output, true, 0, 0, String.Empty, DataRowVersion.Default, DBNull.Value);
//        }

//        /// <summary>
//        /// Adds a new instance of a <see cref="DbParameter"/> object to
//        /// the command.
//        /// </summary>
//        /// <param name="command">The command to add the parameter.</param>
//        /// <param name="name">The name of the parameter.</param>
//        /// <param name="dbType">One of the <see cref="DbType"/> values.</param>
//        /// <param name="size">The maximum size of the data within the
//        /// column.</param>
//        /// <param name="direction">One of the
//        /// <see cref="ParameterDirection"/> values.</param>
//        /// <param name="nullable">A value indicating whether the
//        /// parameter accepts <see langword="null"/> (<b>Nothing</b> in Visual
//        /// Basic) values.</param>
//        /// <param name="precision">The maximum number of digits used to
//        /// represent the <paramref name="value"/>.</param>
//        /// <param name="scale">The number of decimal places to which
//        /// <paramref name="value"/> is resolved.</param>
//        /// <param name="sourceColumn">The name of the source column
//        /// mapped to the DataSet and used for loading or returning the
//        /// <paramref name="value"/>.</param>
//        /// <param name="sourceVersion">One of the
//        /// <see cref="DataRowVersion"/> values.</param>
//        /// <param name="value">The value of the parameter.</param>

//        public virtual void AddParameter(DbCommand command, string name, NpgsqlDbType dbType, int size, ParameterDirection direction, bool nullable, byte precision, byte scale, string sourceColumn, DataRowVersion sourceVersion, object value)
//        {
//            DbParameter parameter = this.CreateParameter(name, dbType, size, direction, nullable, precision, scale, sourceColumn, sourceVersion, value);
//            command.Parameters.Add(parameter);
//        }

//        /// <summary>
//        /// Adds a new instance of a <see cref="DbParameter"/> object to
//        /// the command.
//        /// </summary>
//        /// <param name="command">The command to add the parameter.</param>
//        /// <param name="name">The name of the parameter.</param>
//        /// <param name="dbType">One of the <see cref="NpgsqlDbType"/>
//        /// values.</param>
//        /// <param name="direction">One of the
//        /// <see cref="ParameterDirection"/> values.</param>
//        /// <param name="sourceColumn">The name of the source column
//        /// mapped to the DataSet and used for loading or returning the
//        /// <paramref name="value"/>.</param>
//        /// <param name="sourceVersion">One of the
//        /// <see cref="DataRowVersion"/> values.</param>
//        /// <param name="value">The value of the parameter.</param>

//        public void AddParameter(DbCommand command, string name, NpgsqlDbType dbType, ParameterDirection direction, string sourceColumn, DataRowVersion sourceVersion, object value)
//        {
//            this.AddParameter(command, name, dbType, 0, direction, false, 0, 0, sourceColumn, sourceVersion, value);
//        }

//        /// <summary>
//        /// Builds a value parameter name for the current database.
//        /// </summary>
//        /// <param name="name">The name of the parameter.</param>
//        /// <returns>A correctly formatted parameter name.</returns>
//        public override string BuildParameterName(string name)
//        {
//            //if (name[0] != ParameterToken)
//            //{
//            //    return name.Insert(0, new string(ParameterToken, 1));
//            //}
//            return name;
//        }

//        /// <summary>
//        /// Configures a given <see cref="DbParameter"/>.
//        /// </summary>
//        /// <param name="parameter">The parameter.</param>
//        /// <param name="name">The name of the parameter.</param>
//        /// <param name="dbType">One of the <see cref="NpgsqlDbType"/>
//        /// values.</param>
//        /// <param name="size">The maximum size of the data within the
//        /// column.</param>
//        /// <param name="direction">One of the
//        /// <see cref="ParameterDirection"/> values.</param>
//        /// <param name="nullable">A value indicating whether the
//        /// parameter accepts <see langword="null"/> (<b>Nothing</b> in Visual
//        /// Basic) values.</param>
//        /// <param name="precision">The maximum number of digits used to
//        /// represent the <paramref name="value"/>.</param>
//        /// <param name="scale">The number of decimal places to which
//        /// <paramref name="value"/> is resolved.</param>
//        /// <param name="sourceColumn">The name of the source column
//        /// mapped to the DataSet and used for loading or returning the
//        /// <paramref name="value"/>.</param>
//        /// <param name="sourceVersion">One of the
//        /// <see cref="DataRowVersion"/> values.</param>
//        /// <param name="value">The value of the parameter.</param>

//        protected virtual void ConfigureParameter(NpgsqlParameter parameter, string name, NpgsqlDbType dbType, int size, ParameterDirection direction, bool nullable, byte precision, byte scale, string sourceColumn, DataRowVersion sourceVersion, object value)
//        {
//            parameter.NpgsqlDbType = dbType;
//            parameter.Size = size;
//            parameter.Value = (value == null) ? DBNull.Value : value;
//            parameter.Direction = direction;
//            parameter.IsNullable = nullable;
//            parameter.Precision = precision;
//            parameter.Scale = scale;
//            parameter.SourceColumn = sourceColumn;
//            parameter.SourceVersion = sourceVersion;
//        }

//        /// <summary>
//        /// Adds a new instance of a <see cref="DbParameter"/> object.
//        /// </summary>
//        /// <param name="name">The name of the parameter.</param>
//        /// <param name="dbType">One of the <see cref="DbType"/> values.</param>
//        /// <param name="size">The maximum size of the data within the
//        /// column.</param>
//        /// <param name="direction">One of the
//        /// <see cref="ParameterDirection"/> values.</param>
//        /// <param name="nullable">A value indicating whether the
//        /// parameter accepts <see langword="null"/> (<b>Nothing</b> in Visual
//        /// Basic) values.</param>
//        /// <param name="precision">The maximum number of digits used to
//        /// represent the <paramref name="value"/>.</param>
//        /// <param name="scale">The number of decimal places to which
//        /// <paramref name="value"/> is resolved.</param>
//        /// <param name="sourceColumn">The name of the source column
//        /// mapped to the DataSet and used for loading or returning the
//        /// <paramref name="value"/>.</param>
//        /// <param name="sourceVersion">One of the
//        /// <see cref="DataRowVersion"/> values.</param>
//        /// <param name="value">The value of the parameter.</param>
//        /// <returns></returns>

//        protected DbParameter CreateParameter(string name, NpgsqlDbType dbType, int size, ParameterDirection direction, bool nullable, byte precision, byte scale, string sourceColumn, DataRowVersion sourceVersion, object value)
//        {
//            NpgsqlParameter param = this.CreateParameter(name) as NpgsqlParameter;
//            this.ConfigureParameter(param, name, dbType, size, direction, nullable, precision, scale, sourceColumn, sourceVersion, value);
//            return param;
//        }

//        /// <summary>
//        /// Retrieves parameter information from the stored procedure specified
//        /// in the <see cref="DbCommand"/> and populates the Parameters
//        /// collection of the specified <see cref="DbCommand"/> object.
//        /// </summary>
//        /// <param name="discoveryCommand">The <see cref="DbCommand"/> to do
//        /// the discovery.</param>
//        /// <remarks>The <see cref="DbCommand"/> must be a
//        /// <see cref="NpgsqlCommand"/> instance.</remarks>
//        protected override void DeriveParameters(DbCommand discoveryCommand)
//        {
//            NpgsqlCommandBuilder.DeriveParameters((NpgsqlCommand)discoveryCommand);
//        }

//        /// <summary>
//        /// Determines if the number of parameters in the command matches the
//        /// array of parameter values.
//        /// </summary>
//        /// <param name="command">The <see cref="DbCommand"/> containing the
//        /// parameters.</param>
//        /// <param name="values">The array of parameter values.</param>
//        /// <returns>
//        /// 	<see langword="true"/> if the number of parameters and
//        /// values match; otherwise, <see langword="false"/>.
//        /// </returns>
//        protected override bool SameNumberOfParametersAndValues(DbCommand command, object[] values)
//        {
//            int returnParameterCount = 0;
//            int numberOfParametersToStoredProcedure = command.Parameters.Count - returnParameterCount;
//            int numberOfValuesProvidedForStoredProcedure = values.Length;
//            return numberOfParametersToStoredProcedure == numberOfValuesProvidedForStoredProcedure;
//        }

//        /// <summary>
//        /// Sets the RowUpdated event for the data adapter.
//        /// </summary>
//        /// <param name="adapter">The <see cref="DbDataAdapter"/> to set the
//        /// event.</param>
//        protected override void SetUpRowUpdatedEvent(DbDataAdapter adapter)
//        {
//            ((NpgsqlDataAdapter)adapter).RowUpdated += new NpgsqlRowUpdatedEventHandler(OnNpgSqlRowUpdated);
//        }
//        #endregion

//        #region Public Static methods
//        /// <summary>
//        /// Checks if a database command is a Npgsql command and converts.
//        /// </summary>
//        /// <param name="command">The command.</param>
//        /// <returns>converted NpgsqlCommand</returns>
//        public static NpgsqlCommand CheckIfNpgsqlCommand(DbCommand command)
//        {
//            NpgsqlCommand npgsqlCommand = command as NpgsqlCommand;
//            if (npgsqlCommand == null)
//                throw new ArgumentException("command NULL");

//            return npgsqlCommand;
//        }
//        #endregion

//        #region Private methods
//        /// <summary>
//        /// Called when [my SQL row updated].
//        /// </summary>
//        /// <param name="sender">The sender.</param>
//        /// <param name="rowThatCouldNotBeWritten">The <see cref="NpgsqlRowUpdatedEventArgs"/> instance containing the event data.</param>
//        /// <devdoc>
//        /// Listens for the RowUpdate event on a data adapter to support
//        /// UpdateBehavior.Continue
//        /// </devdoc>
//        private void OnNpgSqlRowUpdated(object sender, NpgsqlRowUpdatedEventArgs rowThatCouldNotBeWritten)
//        {
//            if (rowThatCouldNotBeWritten.RecordsAffected == 0)
//            {
//                if (rowThatCouldNotBeWritten.Errors != null)
//                {
//                    //rowThatCouldNotBeWritten.Row.RowError = Resources.ExceptionMessageUpdateDataSetRowFailure;
//                    rowThatCouldNotBeWritten.Status = UpdateStatus.SkipCurrentRow;
//                }
//            }
//        }
//        #endregion

//        public char ParameterToken { get; set; }

//    }
//}