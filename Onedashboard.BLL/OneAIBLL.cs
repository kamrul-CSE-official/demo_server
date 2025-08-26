using Microsoft.AspNetCore.Mvc;
using OneDashboard.DAL;
using OneDashboard.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneDashboard.BLL
{
    public class OneAIBLL : ControllerBase
    {
        public readonly OneAIDAL _oneAIDAL;

        public OneAIBLL(OneAIDAL oneAiDAL)
        {
            _oneAIDAL = oneAiDAL;
        }

        public async Task<List<SendMessageModel>?> SendMessage(SendMessageModel? obj)
        {
            return await _oneAIDAL.sendMessage(obj);
        }

        public async Task<List<NumberOfActiveUsersModel>?> NumberOfActiveUssers(NumberOfActiveUsersModel? obj)
        {
            return await _oneAIDAL.NumberOfActiveUssers(obj);
        }


        public async Task<List<SendMessageModel>?> GetMessagesThrowParentId(SendMessageModel? obj)
        {
            return await _oneAIDAL.GetMessagesThrowParentId(obj);
        }

        public async Task<List<EmplyeeImageRandomModel>?> GetEmpRandomImags()
        {
            return await _oneAIDAL.GetEmpRandomImags();
        }

        public async Task<List<NewMessageModel>?> SendNewChatSend(NewMessageModel obj)
        {
            return await _oneAIDAL.SendNewChatSend(obj);
        }

        public async Task<List<ChatHistoryModel>?> ChatHistoryGet(ChatHistoryModel obj)
        {
            return await _oneAIDAL.ChatHistoryGet(obj);
        }

    }
}
