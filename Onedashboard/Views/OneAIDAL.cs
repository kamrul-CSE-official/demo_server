using OneDashboard.DAL.Data;
using OneDashboard.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace OneDashboard.DAL
{
    public class OneAIDAL
    {
        private readonly Execute _exec;

        public OneAIDAL(Execute exec)
        {
            _exec = exec;
        }



        public async Task<List<SendMessageModel>?> sendMessage(SendMessageModel obj)
        {
            try
            {
                List<SendMessageModel>? result = await _exec.QueryAsync<SendMessageModel, SendMessageModel>("[ERP].[Dashboard].[spDepartment]", obj, true);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while executing the Department Information stored procedure.", ex);
            }
        }


        public async Task<List<NumberOfActiveUsersModel>?> NumberOfActiveUssers(NumberOfActiveUsersModel obj)
        {
            try
            {
                List<NumberOfActiveUsersModel>? result = await _exec.QueryAsync<NumberOfActiveUsersModel, NumberOfActiveUsersModel>("[OneProduction].[OneAI].[spTotalNumbersOfUsers]", obj, true);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while executing the Department Information stored procedure.", ex);
            }
        }


        public async Task<List<SendMessageModel>?> GetMessagesThrowParentId(SendMessageModel obj)
        {
            try
            {
                List<SendMessageModel>? result = await _exec.QueryAsync<SendMessageModel, SendMessageModel>("[OneProduction].[OneAI].[spGetChatMessages]", obj, true);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while executing the Department Information stored procedure.", ex);
            }
        }


        public async Task<List<EmplyeeImageRandomModel>?> GetEmpRandomImags()
        {
            try
            {
                EmplyeeImageRandomModel obj = new EmplyeeImageRandomModel();
                List<EmplyeeImageRandomModel>? result = await _exec.QueryAsync<EmplyeeImageRandomModel, EmplyeeImageRandomModel>("[OneProduction].[OneAI].[spGetRandomFiveUsersImage]", obj, true);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error ocurred! ", ex);
            }
        }



        public async Task<List<NewMessageModel>?> SendNewChatSend(NewMessageModel obj)
        {
            try
            {
                if (obj.ResponseText == null)
                {
                    obj.Role = "user";
                    List<NewMessageModel>? result = await _exec.QueryAsync<NewMessageModel, NewMessageModel>("[OneProduction].[OneAI].[spSendNewMessage]", obj, true);
                    return result;
                }
                else
                {
                    obj.Content = obj.ResponseText;
                    obj.Role = "model";
                    List<NewMessageModel>? result = await _exec.QueryAsync<NewMessageModel, NewMessageModel>("[OneProduction].[OneAI].[spSendNewMessage]", obj, true);
                    return result;
                }
                
            }
            catch (Exception ex)
            {
                throw new Exception("DAL Error - SendNewChatAsync failed", ex);
            }
        }


        public async Task<List<ChatHistoryModel>?> ChatHistoryGet(ChatHistoryModel obj)
        {
            try
            {
               
                List<ChatHistoryModel>? result = await _exec.QueryAsync<ChatHistoryModel, ChatHistoryModel>("[OneProduction].[OneAI].[spGetChatHistory]", obj, true);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error ocurred! ", ex);
            }
        }


    }
}
