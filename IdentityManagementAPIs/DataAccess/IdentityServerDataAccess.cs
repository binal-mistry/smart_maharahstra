using IdentityManagementAPIs.DataStructures;
using IdentityManagementAPIs.Model;
using IdentityManagementAPIs.Model.KeyCloak;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace IdentityManagementAPIs.DataAccess
{
    public class IdentityServerDataAccess
    {
        #region Common Properties

        //BaseDataAccess dbConnection; // for database connection
        DataSet ds;
        NpgsqlCommand dbCmd = new NpgsqlCommand();  // for postresg command 
        private KeyCloakAPIs apiObject = null;
        #endregion

        #region DBFunctions
        internal Responses InsertMenu(Menu menuModel)
        {
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spInsertMenu_v1";

                try
                {
                    string cmdText = "SELECT * from " + spName + "(@p_menuname, @p_url, @p_imgurl, @p_displayseqno, @p_realmid ,@p_isparent, @p_clientid, @p_parentid, @p_isclientmenu, @p_menumappingid)";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_menuname", NpgsqlDbType.Text, menuModel.MenuName);
                        cmd.Parameters.AddWithValue("p_url", NpgsqlDbType.Text, menuModel.Url);
                        cmd.Parameters.AddWithValue("p_imgurl", NpgsqlDbType.Text, menuModel.ImgUrl);
                        cmd.Parameters.AddWithValue("p_displayseqno", NpgsqlDbType.Integer, menuModel.DisplaySeqNo);
                        cmd.Parameters.AddWithValue("p_realmid", NpgsqlDbType.Text, menuModel.RealmID);
                        cmd.Parameters.AddWithValue("p_isparent", NpgsqlDbType.Boolean, menuModel.isParent);
                        cmd.Parameters.AddWithValue("p_clientid", NpgsqlDbType.Text, menuModel.ClientID);
                        cmd.Parameters.AddWithValue("p_parentid", NpgsqlDbType.Integer, menuModel.ParentMenuID);
                        cmd.Parameters.AddWithValue("p_isclientmenu", NpgsqlDbType.Boolean, menuModel.IsClientMenu);
                        cmd.Parameters.AddWithValue("p_menumappingid", NpgsqlDbType.Integer, menuModel.menumappingid);

                        object response = cmd.ExecuteScalar();
                        if (response == null)
                        {
                            return Responses.FailOnError;
                        }
                        else
                        {
                            return (Responses)((int)response);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    return Responses.FailOnError;
                }
            }
        }

        internal Responses InsertMenuReturnID(Menu menuModel, out int menuID)
        {
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spinsertmenu_id";

                try
                {
                    string cmdText = "SELECT * from " + spName + "(@p_menuname, @p_url, @p_imgurl, @p_displayseqno, @p_realmid, @p_clientid, @p_parentid, @p_isclientmenu)";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_menuname", NpgsqlDbType.Text, menuModel.MenuName);
                        cmd.Parameters.AddWithValue("p_url", NpgsqlDbType.Text, menuModel.Url);
                        cmd.Parameters.AddWithValue("p_imgurl", NpgsqlDbType.Text, menuModel.ImgUrl);
                        cmd.Parameters.AddWithValue("p_displayseqno", NpgsqlDbType.Integer, menuModel.DisplaySeqNo);
                        cmd.Parameters.AddWithValue("p_realmid", NpgsqlDbType.Text, menuModel.RealmID);
                        cmd.Parameters.AddWithValue("p_clientid", NpgsqlDbType.Text, menuModel.ClientID);
                        cmd.Parameters.AddWithValue("p_parentid", NpgsqlDbType.Integer, menuModel.ParentMenuID);
                        cmd.Parameters.AddWithValue("p_isclientmenu", NpgsqlDbType.Boolean, menuModel.IsClientMenu);

                        NpgsqlParameter outparamMenuID = new NpgsqlParameter("@p_menuid", NpgsqlDbType.Integer)
                        {
                            Direction = ParameterDirection.Output
                        };

                        NpgsqlParameter outparamResponse = new NpgsqlParameter("@p_response", NpgsqlDbType.Integer)
                        {
                            Direction = ParameterDirection.Output
                        };

                        cmd.Parameters.Add(outparamMenuID);
                        cmd.Parameters.Add(outparamResponse);

                        int ret = cmd.ExecuteNonQuery();
                        menuID = (int) outparamMenuID.Value;
                        return (Responses)((int)outparamResponse.Value);
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    menuID = 0;
                    return Responses.FailOnError;
                }
            }
        }


        internal Responses UpdateMenu(Menu menuModel)
        {
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spUpdateMenu_v1";

                try
                {
                    string cmdText = "SELECT * from " + spName + "(@p_menuid, @p_menuname, @p_url, @p_imgurl, @p_displayseqno, @p_realmid, @p_isparent, @p_clientid, @p_parentid, @p_isclientmenu, @p_menumappingid)";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_menuid", NpgsqlDbType.Integer, menuModel.MenuID);
                        cmd.Parameters.AddWithValue("p_menuname", NpgsqlDbType.Text, menuModel.MenuName);
                        cmd.Parameters.AddWithValue("p_url", NpgsqlDbType.Text, menuModel.Url);
                        cmd.Parameters.AddWithValue("p_imgurl", NpgsqlDbType.Text, menuModel.ImgUrl);
                        cmd.Parameters.AddWithValue("p_displayseqno", NpgsqlDbType.Integer, menuModel.DisplaySeqNo);
                        cmd.Parameters.AddWithValue("p_realmid", NpgsqlDbType.Text, menuModel.RealmID);
                        cmd.Parameters.AddWithValue("p_isparent", NpgsqlDbType.Boolean, menuModel.isParent);
                        cmd.Parameters.AddWithValue("p_clientid", NpgsqlDbType.Text, menuModel.ClientID);
                        cmd.Parameters.AddWithValue("p_parentid", NpgsqlDbType.Integer, menuModel.ParentMenuID);
                        cmd.Parameters.AddWithValue("p_isclientmenu", NpgsqlDbType.Boolean, menuModel.IsClientMenu);
                        cmd.Parameters.AddWithValue("p_menumappingid", NpgsqlDbType.Integer, menuModel.menumappingid);

                        object response = cmd.ExecuteScalar();
                        if (response == null)
                        {
                            return Responses.FailOnError;
                        }
                        else
                        {
                            return (Responses)((int)response);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    return Responses.FailOnError;
                }
            }
        }

        internal Responses DeleteMenu(int MenuID)
        {
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spDeleteMenu";

                try
                {
                    string cmdText = "SELECT * from " + spName + "(@p_menuid)";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_menuid", NpgsqlDbType.Integer, MenuID);

                        object response = cmd.ExecuteScalar();
                        if (response == null)
                        {
                            return Responses.FailOnError;
                        }
                        else
                        {
                            return (Responses)((int)response);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    return Responses.FailOnError;
                }
            }
        }

        internal Responses InsertRoleMenuMappings(RoleMenuMapping rolemenumappings)
        {
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spInsertRoleMenu";

                try
                {
                    string cmdText = "SELECT * from " + spName + "(@p_menuid, @p_roleid, @p_permissions)";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_menuid", NpgsqlDbType.Integer, rolemenumappings.MenuID);
                        cmd.Parameters.AddWithValue("p_roleid", NpgsqlDbType.Text, rolemenumappings.RoleID);
                        cmd.Parameters.AddWithValue("p_permissions", NpgsqlDbType.Integer, rolemenumappings.Permissions);

                        object response = cmd.ExecuteScalar();
                        if (response == null)
                        {
                            return Responses.FailOnError;
                        }
                        else
                        {
                            return (Responses)((int)response);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    return Responses.FailOnError;
                }
            }
        }

        internal Responses UpdateRoleMenuMapping(RoleMenuMapping rolemenumapping)
        {
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spUpdateRoleMenu";

                try
                {
                    string cmdText = "SELECT * from " + spName + "(@p_rolemenuid, @p_menuid, @p_roleid, @p_permissions)";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_rolemenuid", NpgsqlDbType.Integer, rolemenumapping.RoleMenuID);
                        cmd.Parameters.AddWithValue("p_menuid", NpgsqlDbType.Integer, rolemenumapping.MenuID);
                        cmd.Parameters.AddWithValue("p_roleid", NpgsqlDbType.Text, rolemenumapping.RoleID);
                        cmd.Parameters.AddWithValue("p_permissions", NpgsqlDbType.Integer, rolemenumapping.Permissions);

                        object response = cmd.ExecuteScalar();
                        if (response == null)
                        {
                            return Responses.FailOnError;
                        }
                        else
                        {
                            return (Responses)((int)response);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    return Responses.FailOnError;
                }
            }
        }

        internal Responses DeleteRoleMenuMappings(string RoleID)
        {
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spdeleterolemenumappings";

                try
                {
                    string cmdText = "SELECT * from " + spName + "(@p_roleid)";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_roleid", NpgsqlDbType.Text, RoleID);

                        object response = cmd.ExecuteScalar();
                        if (response == null)
                        {
                            return Responses.FailOnError;
                        }
                        else
                        {
                            return (Responses)((int)response);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    return Responses.FailOnError;
                }
            }
        }

        internal Responses DeleteRoleMenuMapping(int RoleMenuID)
        {
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spdeleterolemenumapping";

                try
                {
                    string cmdText = "SELECT * from " + spName + "(@p_rolemenuid)";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_rolemenuid", NpgsqlDbType.Integer, RoleMenuID);

                        object response = cmd.ExecuteScalar();
                        if (response == null)
                        {
                            return Responses.FailOnError;
                        }
                        else
                        {
                            return (Responses)((int)response);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    return Responses.FailOnError;
                }
            }
        }

        internal Responses InsertUserMenuMappings(UserMenuMapping usermenumappings)
        {
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spInsertUserMenu";

                try
                {
                    string cmdText = "SELECT * from " + spName + "(@p_menuid, @p_userid, @p_permissions)";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_menuid", NpgsqlDbType.Integer, usermenumappings.MenuID);
                        cmd.Parameters.AddWithValue("p_userid", NpgsqlDbType.Text, usermenumappings.UserID);
                        cmd.Parameters.AddWithValue("p_permissions", NpgsqlDbType.Integer, usermenumappings.Permissions);

                        object response = cmd.ExecuteScalar();
                        if (response == null)
                        {
                            return Responses.FailOnError;
                        }
                        else
                        {
                            return (Responses)((int)response);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    return Responses.FailOnError;
                }
            }
        }

        internal Responses DeleteMenuMappingsofUser(string UserID)
        {
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spdeleteusermenumapping";

                try
                {
                    string cmdText = "SELECT * from " + spName + "(@p_userid)";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_userid", NpgsqlDbType.Text, UserID);

                        object response = cmd.ExecuteScalar();
                        if (response == null)
                        {
                            return Responses.FailOnError;
                        }
                        else
                        {
                            return (Responses)((int)response);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    return Responses.FailOnError;
                }
            }
        }

        internal string FetchRoleMenuAssignedtoUser(string ClientID, string UserID, out Responses response)
        {
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spFetchRoleMenuofClientUser";

                try
                {
                    string cmdText = "SELECT * from " + spName + "('ref1', @p_clientid, @p_userid); fetch all in \"ref1\"";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_clientid", NpgsqlDbType.Text, ClientID);
                        cmd.Parameters.AddWithValue("p_userid", NpgsqlDbType.Text, UserID);

                        DataSet ds = new DataSet();
                        NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd);
                        adapter.Fill(ds);

                        if (ds == null)
                        {
                            response = Responses.FailOnError;
                        }
                        else if (ds.Tables.Count > 1)
                        {
                            response = Responses.Success;
                            return JsonConvert.SerializeObject(ds.Tables[1]);   
                        }
                        else
                            response = Responses.FailOnError;
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    response = Responses.FailOnError;
                    return null;
                }
            }
            return null;
        }

        internal string FetchRoleMenuofClient(string ClientID, string RealmID, string RoleID, out Responses response)
        {
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spFetchRoleMenuofClient";

                try
                {
                    string cmdText = "SELECT * from " + spName + "('ref1', @p_clientid, @p_realmid, @p_roleid); fetch all in \"ref1\"";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_clientid", NpgsqlDbType.Text, ClientID);
                        cmd.Parameters.AddWithValue("p_realmid", NpgsqlDbType.Text, RealmID);
                        cmd.Parameters.AddWithValue("p_roleid", NpgsqlDbType.Text, RoleID);

                        DataSet ds = new DataSet();
                        NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd);
                        adapter.Fill(ds);

                        if (ds == null)
                        {
                            response = Responses.FailOnError;
                        }
                        else if (ds.Tables.Count > 1)
                        {
                            response = Responses.Success;
                            return JsonConvert.SerializeObject(ds.Tables[1]);
                        }
                        else
                            response = Responses.FailOnError;
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    response = Responses.FailOnError;
                    return null;
                }
            }
            return null;
        }

        internal string FetchMenuofClient(string RealmID, string ClientID, out Responses response)
        {
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spFetchMenuofClient";

                try
                {
                    string cmdText = "SELECT * from " + spName + "('ref1', @p_clientid, @p_realmid); fetch all in \"ref1\"";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_clientid", NpgsqlDbType.Text, ClientID);
                        cmd.Parameters.AddWithValue("p_realmid", NpgsqlDbType.Text, RealmID);

                        DataSet ds = new DataSet();
                        NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd);
                        adapter.Fill(ds);

                        if (ds == null)
                        {
                            response = Responses.FailOnError;
                        }
                        else if (ds.Tables.Count > 1)
                        {
                            response = Responses.Success;
                            return JsonConvert.SerializeObject(ds.Tables[1]);
                        }
                        else
                            response = Responses.FailOnError;
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    response = Responses.FailOnError;
                    return null;
                }
            }
            return null;
        }

        internal string FetchUserDetails(string UserID, out Responses response)
        {
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spFetchUserDetails";

                try
                {
                    string cmdText = "SELECT * from " + spName + "('ref1', @p_UserID); fetch all in \"ref1\"";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_UserID", NpgsqlDbType.Text, UserID);

                        DataSet ds = new DataSet();
                        NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd);
                        adapter.Fill(ds);

                        if (ds == null)
                        {
                            response = Responses.FailOnError;
                        }
                        else if (ds.Tables.Count > 1)
                        {
                            response = Responses.Success;
                            return JsonConvert.SerializeObject(ds.Tables[1]);
                        }
                        else
                            response = Responses.FailOnError;
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    response = Responses.FailOnError;
                    return null;
                }
            }
            return null;
        }

        internal string FetchUserID(string UsernameorEmail, string realmname, bool isEmail)
        {
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spFetchUserID";

                try
                {
                    string cmdText = "SELECT * from " + spName + "(:p_usernameemail,";

                    if (!string.IsNullOrEmpty(realmname))
                        cmdText += ":p_realmname,";

                    cmdText += " :p_isemail);";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_usernameemail", NpgsqlDbType.Text, UsernameorEmail);
                        if (!string.IsNullOrEmpty(realmname))
                            cmd.Parameters.AddWithValue("p_realmname", NpgsqlDbType.Text, realmname);
                        cmd.Parameters.AddWithValue("p_isemail", NpgsqlDbType.Boolean, isEmail);
                        
                        DataSet ds = new DataSet();
                        object response = cmd.ExecuteScalar();
                        if (response == null)
                        {
                            return null;
                        }
                        else 
                        {
                            return response.ToString();
                        }
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                }
            }
            return null;
        }

        internal string FetchRoleID(string role, string client_id)
        {
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spfetchroleid";

                try
                {
                    string cmdText = "SELECT * from " + spName + "(@p_rolename, @p_clientid);";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_rolename", NpgsqlDbType.Text, role);
                        cmd.Parameters.AddWithValue("p_clientid", NpgsqlDbType.Text, client_id);

                        DataSet ds = new DataSet();
                        object response = cmd.ExecuteScalar();
                        if (response == null)
                        {
                            return null;
                        }
                        else
                        {
                            return response.ToString();
                        }
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                }
            }
            return null;
        }

        internal string FetchClientID(string client_id, string realm_id)
        {
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spfetchclientid";

                try
                {
                    string cmdText = "SELECT * from " + spName + "(@p_clientname, @p_realmid);";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_clientname", NpgsqlDbType.Text, client_id);
                        cmd.Parameters.AddWithValue("p_realmid", NpgsqlDbType.Text, realm_id);

                        DataSet ds = new DataSet();
                        object response = cmd.ExecuteScalar();
                        if (response == null)
                        {
                            return null;
                        }
                        else
                        {
                            return response.ToString();
                        }
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                }
            }
            return null;
        }


        internal List<RoleDetails> FetchRoleDetails(string ClientID, string RoleID, string RealmID, out Responses response)
        {
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spfetchroledetails";

                try
                {
                    string cmdText = "SELECT * from " + spName + "('ref1', @p_clientid, @p_roleid, @p_realmid); fetch all in \"ref1\"";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_clientid", NpgsqlDbType.Text, ClientID);
                        cmd.Parameters.AddWithValue("p_roleid", NpgsqlDbType.Text, ((RoleID == null) ? DBNull.Value.ToString() : RoleID));
                        cmd.Parameters.AddWithValue("p_realmid", NpgsqlDbType.Text, RealmID);

                        DataSet ds = new DataSet();
                        NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd);
                        adapter.Fill(ds);

                        if (ds == null)
                        {
                            response = Responses.FailOnError;
                        }
                        else if (ds.Tables.Count == 1)
                        {
                            response = Responses.NotFound;
                        }
                        else if (ds.Tables.Count > 1)
                        {
                            response = Responses.Success;

                            List<RoleDetails> lstRoleDetails = new List<RoleDetails>();

                            foreach (DataRow row in ds.Tables[1].Rows)
                            {
                                RoleDetails roleDetails = new RoleDetails();

                                roleDetails.RoleID = row["RoleID"].ToString();
                                roleDetails.RoleName = row["RoleName"].ToString();
                                roleDetails.ClientName = row["ClientName"].ToString();
                                roleDetails.Description = Convert.ToString(row["description"]);
                                roleDetails.ClientRole = Convert.ToBoolean(row["ClientRole"].ToString());
                                roleDetails.UsersAssignedtoRole = row["UsersAssigned"].ToString().Split(",").ToList();

                                lstRoleDetails.Add(roleDetails);
                            }

                            return lstRoleDetails;

                        }
                        else
                            response = Responses.FailOnError;
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    response = Responses.FailOnError;
                    return null;
                }
            }
            return null;
        }

        internal string FetchClientDetails(string ClientID, string RealmID, out Responses response)
        {
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spfetchclientdetails";

                try
                {
                    string cmdText = "SELECT * from " + spName + "('ref1', @p_realmid, @p_clientid); fetch all in \"ref1\"";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_clientid", NpgsqlDbType.Text, ClientID);
                        cmd.Parameters.AddWithValue("p_realmid", NpgsqlDbType.Text, RealmID);

                        DataSet ds = new DataSet();
                        NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd);
                        adapter.Fill(ds);

                        if (ds == null)
                        {
                            response = Responses.FailOnError;
                        }
                        else if (ds.Tables.Count > 1)
                        {
                            if (ds.Tables[1].Rows.Count > 0)
                            {
                                response = Responses.Success;
                                return JsonConvert.SerializeObject(ds.Tables[1]);
                            }
                            else
                                response = Responses.NotFound; 
                           
                        }
                        else
                            response = Responses.FailOnError;
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    response = Responses.FailOnError;
                    return null;
                }
                return null;
            }
        }

        internal int AssignRoletoServiceAccountUser(string RealmID, string ID, string Client_ID)
        {
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spAssignRightstoServiceAccountUser";

                try
                {
                    string cmdText = "SELECT * from " + spName + "( @p_realmid, @p_clientid, @p_client_id);";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_realmid", NpgsqlDbType.Text, RealmID);
                        cmd.Parameters.AddWithValue("p_clientid", NpgsqlDbType.Text, ID);
                        cmd.Parameters.AddWithValue("p_client_id", NpgsqlDbType.Text, Client_ID);

                        int retVal = Convert.ToInt32(cmd.ExecuteScalar());
                        return retVal;
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    return 0;
                }
                return 0;
            }
        }

        internal string FetchUsers(string RealmID, out Responses response)
        {
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spFetchUsersofRealm";

                try
                {
                    string cmdText = "SELECT * from " + spName + "('ref1', @p_realmid); fetch all in \"ref1\"";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_realmid", NpgsqlDbType.Text, RealmID);

                        DataSet ds = new DataSet();
                        NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd);
                        adapter.Fill(ds);

                        if (ds == null)
                        {
                            response = Responses.FailOnError;
                        }
                        else if (ds.Tables.Count > 1)
                        {
                            if (ds.Tables[1].Rows.Count > 0)
                            {
                                response = Responses.Success;
                                return JsonConvert.SerializeObject(ds.Tables[1]);
                            }
                            else
                                response = Responses.NotFound;
                        }
                        else
                            response = Responses.FailOnError;
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    response = Responses.FailOnError;
                    return null;
                }
                return null;
            }
        }

        internal string FetchRealmClientDetails(string emailid, out HttpStatusCode response)
        {
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spfetchrealmclientfromusermail";

                try
                {
                    string cmdText = "SELECT * from " + spName + "('ref1', @p_emailid); fetch all in \"ref1\"";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_emailid", NpgsqlDbType.Text, emailid);

                        DataSet ds = new DataSet();
                        NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd);
                        adapter.Fill(ds);

                        if (ds == null)
                        {
                            response = HttpStatusCode.InternalServerError;
                        }
                        else if (ds.Tables.Count > 1)
                        {
                            if (ds.Tables[1].Rows.Count == 0)
                            {
                                response = HttpStatusCode.NotFound;
                            }
                            else
                            { 
                                response = HttpStatusCode.OK;
                            }
                            return JsonConvert.SerializeObject(ds.Tables[1]);
                        }
                        else
                            response = HttpStatusCode.InternalServerError;
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    response = HttpStatusCode.InternalServerError;
                    return null;
                }
                return null;
            }
        }

        internal string FetchRealmDetailsFromUsername(string username, out HttpStatusCode response)
        {           
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spfetchrealmclientfromuserusername";

                try
                {
                    string cmdText = "SELECT * from " + spName + "('ref1', @p_username); fetch all in \"ref1\"";

                    dbconn.Open();                    
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_username", NpgsqlDbType.Text, username);

                        DataSet ds = new DataSet();
                        NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd);
                        adapter.Fill(ds);

                        if (ds == null)
                        {
                            response = HttpStatusCode.InternalServerError;
                        }
                        else if (ds.Tables.Count > 1)
                        {
                            if (ds.Tables[1].Rows.Count == 0)
                            {
                                response = HttpStatusCode.NotFound;
                            }
                            else
                            {
                                response = HttpStatusCode.OK;
                            }
                            return JsonConvert.SerializeObject(ds.Tables[1]);
                        }
                        else
                            response = HttpStatusCode.InternalServerError;
                    }
                }
                catch (Exception ex)
                {                                        
                    response = HttpStatusCode.InternalServerError;                   
                    return null;
                }                
                return null;
            }
        }

        internal string FetchMenuofClientAdmin(string RealmID, string ClientID, List<ClientMenus> MenuName, out Responses response)
        {

            List<ClientMenus> ClientAdminMenuList = new List<ClientMenus>();
            ClientAdminMenuList.Clear();


            try
            {
                for (int i = 0; i < MenuName.Count; i++)
                {

                    DataTable DtMenu = SpFetchMenuofClientAdmin(RealmID, ClientID, MenuName[i].MenuName);

                    if (DtMenu.Rows.Count > 0)
                    {

                        for (int m = 0; m < DtMenu.Rows.Count; m++)
                        {
                            ClientMenus menurow = new ClientMenus();
                            menurow.MenuID = Convert.ToInt32(DtMenu.Rows[m]["MenuID"]);
                            menurow.MenuName = Convert.ToString(DtMenu.Rows[m]["MenuName"]);
                            menurow.IsParentMenu = Convert.ToBoolean(DtMenu.Rows[m]["IsParentMenu"]);
                            if (!String.IsNullOrEmpty(Convert.ToString(DtMenu.Rows[m]["ParentMenuID"])))
                            {
                                menurow.ParentMenuID = Convert.ToInt32(DtMenu.Rows[m]["ParentMenuID"]);
                            }
                            menurow.MenuUrl = Convert.ToString(DtMenu.Rows[m]["MenuURL"]);
                            menurow.ImgUrl = Convert.ToString(DtMenu.Rows[m]["ImgURL"]);
                            menurow.DisplaySeqNo = Convert.ToInt32(DtMenu.Rows[m]["DisplaySeqNo"]);

                            ClientAdminMenuList.Add(menurow);

                        }

                    }

                }

                if (ClientAdminMenuList.Count == 0)
                {
                    response = Responses.FailOnError;
                    return null;
                }
                else
                {

                    response = Responses.Success;
                    return JsonConvert.SerializeObject(ClientAdminMenuList);

                }


            }
            catch (Exception ex)
            {

                        ex.Message.ToString();
                        response = Responses.FailOnError;
                        return null;
            }



            //using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            //{
            //    string spName = "public.spgetclientadminmenus";

            //    try
            //    {
            //        string cmdText = "SELECT * from " + spName + "('ref1', @p_clientid, @p_realmid); fetch all in \"ref1\"";

            //        dbconn.Open();
            //        using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
            //        {
            //            cmd.Parameters.AddWithValue("p_clientid", NpgsqlDbType.Text, ClientID);
            //            cmd.Parameters.AddWithValue("p_realmid", NpgsqlDbType.Text, RealmID);

            //            DataSet ds = new DataSet();
            //            NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd);
            //            adapter.Fill(ds);

            //            if (ds == null)
            //            {
            //                response = Responses.FailOnError;
            //            }
            //            else if (ds.Tables.Count > 1)
            //            {
            //                response = Responses.Success;
            //                return JsonConvert.SerializeObject(ds.Tables[1]);
            //            }
            //            else
            //                response = Responses.FailOnError;
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        ex.Message.ToString();
            //        response = Responses.FailOnError;
            //        return null;
            //    }
            //}
            //return null;
        }

        private DataTable SpFetchMenuofClientAdmin(string RealmID, string ClientID, string Menuname)
        {
            DataTable DtMenu = new DataTable();
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spgetclientadminmenus";

                try
                {
                    string cmdText = "SELECT * from " + spName + "( @p_clientid, @p_realmid,@p_menuname,'ref1'); fetch all in \"ref1\"";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_clientid", NpgsqlDbType.Text, ClientID);
                        cmd.Parameters.AddWithValue("p_realmid", NpgsqlDbType.Text, RealmID);
                        cmd.Parameters.AddWithValue("p_menuname", NpgsqlDbType.Text, Menuname);
                        DataSet ds = new DataSet();
                        NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd);
                        adapter.Fill(ds);

                        
                          if (ds.Tables.Count > 1)
                        {
                            DtMenu = ds.Tables[1];
                            
                        }
                         
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                     
                    return null;
                }
            }
            return DtMenu;
        }

        internal string FetchUsersinRole(string RealmID, string RoleName, out Responses response)
        {
            using (NpgsqlConnection dbconn = new NpgsqlConnection(DefaultConnection.connectionString))
            {
                string spName = "public.spFetchUsersinRole";

                try
                {
                    string cmdText = "SELECT * from " + spName + "('ref1', @p_Rolename, @p_RealmID); fetch all in \"ref1\"";

                    dbconn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(cmdText, dbconn))
                    {
                        cmd.Parameters.AddWithValue("p_Rolename", NpgsqlDbType.Text, RoleName);
                        cmd.Parameters.AddWithValue("p_RealmID", NpgsqlDbType.Text, RealmID);

                        DataSet ds = new DataSet();
                        NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd);
                        adapter.Fill(ds);

                        if (ds == null)
                        {
                            response = Responses.FailOnError;
                        }
                        else if (ds.Tables.Count > 1)
                        {
                            response = Responses.Success;
                            return JsonConvert.SerializeObject(ds.Tables[1]);
                        }
                        else
                            response = Responses.FailOnError;
                    }
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    response = Responses.FailOnError;
                    return null;
                }
            }
            return null;
        }

        #endregion
    }
}
