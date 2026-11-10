using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace STM_AnNinh.ObjectClass
{
    public class GevemeAPI
    {
        string API_HOST = "https://www.gevme.com/apiv2/api";
        string ACCESS_TOKEN = "hs54Vnoead18OmhYtadEV9xA9rnPXMN0ppB0huaJ";
        //string ACCESS_TOKEN = "yFc6nyp80eeXEc51HJ67J25URYpFszMZfM9ept60";
        string EVENT_ID = "12945193";
        public List<AttendanceGeveme> GetListAttendance()
        {
            DateTime lastFetch = new DateTime(2025, 9, 20);
            var tableData = new List<AttendanceGeveme>();

            // Ngày hiện tại là giới hạn (lấy tới hôm nay)
            DateTime now = DateTime.Now;

            while (lastFetch < now)
            {
                DateTime from = lastFetch;
                DateTime to = lastFetch.AddDays(2);
                long modifiedFrom = new DateTimeOffset(from).ToUnixTimeMilliseconds();
                long modifiedTo = new DateTimeOffset(to).ToUnixTimeMilliseconds();

                var client = new RestClient($"{API_HOST}/events/{EVENT_ID}/attendees");
                var request = new RestRequest();
                request.AddHeader("Authorization", $"Bearer {ACCESS_TOKEN}");
                request.AddParameter("where[approval_status]", "Approved");
                request.AddParameter("modifiedFrom", modifiedFrom);
                request.AddParameter("modifiedTo", modifiedTo);
                try
                {
                    var response = client.Get(request);


                    if (response.IsSuccessful)
                    {
                        if (response.Content != null)
                        {
                            var result = JsonConvert.DeserializeObject<ApiResponse>(response.Content);
                            if (result.data != null)
                            {
                                // Convert sang mảng Attendee
                                Attendee[] attendees = result.data.ToArray();


                                if (attendees.Length > 0)
                                {
                                    foreach (Attendee item in attendees)
                                    {
                                        string name = $"{item.firstname} {item.lastname}";

                                        Image profileImage = null;
                                        string imgUrl = "";
                                        if (item.profile_pic.Count > 0)
                                        {
                                            imgUrl = item.profile_pic[0].ToString();
                                            imgUrl = imgUrl.Replace("https://www.gevme.com/file/location", "https://files.gevme.com");

                                            if (!string.IsNullOrEmpty(imgUrl))
                                            {
                                                try
                                                {
                                                    using (WebClient wc = new WebClient())
                                                    {
                                                        byte[] bytes = wc.DownloadData(imgUrl);
                                                        using (var ms = new System.IO.MemoryStream(bytes))
                                                        {
                                                            profileImage = Image.FromStream(ms);
                                                        }
                                                    }
                                                }
                                                catch { }
                                            }
                                        }


                                        string vehicle_brand = "";
                                        if (item.Vehicle_Brand.Count > 0)
                                        {
                                            vehicle_brand = item.Vehicle_Brand[0].ToString();
                                        }


                                        string vehicle_color = "";
                                        if (item.Vehicle_Color.Count > 0)
                                        {
                                            vehicle_color = item.Vehicle_Color[0].ToString();
                                        }


                                        string id_type = "";
                                        if (item.ID_Type.Count > 0)
                                        {
                                            id_type = item.ID_Type[0].ToString();
                                        }


                                        Image govID_Image = null;
                                        string govID_url = "";
                                        //if (item.gov_id.Count > 0)
                                        //{
                                        //    govID_url = item.gov_id[0].ToString();
                                        //    govID_url = govID_url.Replace("https://www.gevme.com/file/location", "https://files.gevme.com");
                                        //    if (!string.IsNullOrEmpty(govID_url))
                                        //    {
                                        //        try
                                        //        {
                                        //            using (WebClient wc = new WebClient())
                                        //            {
                                        //                byte[] bytes = wc.DownloadData(govID_url);
                                        //                using (var ms = new System.IO.MemoryStream(bytes))
                                        //                {
                                        //                    govID_Image = Image.FromStream(ms);
                                        //                }
                                        //            }
                                        //        }
                                        //        catch { }
                                        //    }
                                        //}

                                        AttendanceGeveme attendance = new AttendanceGeveme();
                                        attendance.attendee_no = item.attendee_no;
                                        attendance.name = name;
                                        attendance.profile_pic = profileImage;
                                        attendance.email = item.email;
                                        attendance.cell_phone = item.cell_phone;
                                        attendance.company = item.company;
                                        attendance.ticket_id = item.ticket_id;
                                        attendance.ticket_name = item.ticket_name;
                                        attendance.payment_status = item.payment_status;
                                        attendance.approval_status = item.approval_status;
                                        attendance.modified = item.modified;
                                        attendance.id_number = item.ID_Number;
                                        attendance.id_type = id_type;
                                        attendance.gov_id_pic = govID_Image;
                                        attendance.vehicle_plate_no = item.Vehicle_Plate_No_;
                                        attendance.vehicle_model = item.Vehicle_Model;
                                        attendance.vehicle_color = vehicle_color;
                                        attendance.vehicle_brand = vehicle_brand;

                                        tableData.Add(attendance);
                                    }
                                }
                            }

                        }

                    }
                    else
                    {
                        StaticPool.SaveToLogFile($"Error: {response.StatusCode}\n{response.Content}");
                    }

                }
                catch (Exception ex)
                {
                    StaticPool.SaveToLogFile($"Exception: {ex.Message}");
                }
                lastFetch = to;
            }
            

            return tableData;
        }
    }
    public class AttendanceGeveme
    {
        public int attendee_no { get; set; }
        public string name { get; set; }
        public Image profile_pic { get; set; }
        public string email { get; set; }
        public string cell_phone { get; set; }
        public string company { get; set; }
        public string ticket_id { get; set; }
        public string ticket_name { get; set; }
        public string payment_status { get; set; }
        public string approval_status { get; set; }
        public string modified { get; set; }
        public string id_number { get; set; }
        public string id_type { get; set; }
        public Image gov_id_pic { get; set; }
        public string vehicle_plate_no { get; set; }
        public string vehicle_model { get; set; }
        public string vehicle_color { get; set; }
        public string vehicle_brand { get; set; }
    }
    public class ApiResponse
    {
        public int total { get; set; }
        public int per_page { get; set; }
        public int current_page { get; set; }
        public int last_page { get; set; }
        public string next_page_url { get; set; }
        public string prev_page_url { get; set; }
        public int? from { get; set; }   // nullable int
        public int? to { get; set; }     // nullable int
        public List<Attendee> data { get; set; }
    }

    public class Attendee
    {
        public string _id { get; set; }
        public string eventId { get; set; }
        public string organization { get; set; }
        public string client_id { get; set; }
        public string ip_address { get; set; }
        public string company_id { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string email { get; set; }
        public string cell_phone { get; set; }
        public string company { get; set; }
        public string cart_id { get; set; }
        public string order { get; set; }
        public List<string> order_item { get; set; }
        public string ticket_id { get; set; }
        public string ticket_name { get; set; }
        public string ticket_amount { get; set; }
        public string created_by { get; set; }
        public string modified_by { get; set; }
        public string payment_status { get; set; }
        public string approval_status { get; set; }
        public string buyer { get; set; }
        public string modified { get; set; }
        public string created { get; set; }
        public int attendee_no { get; set; }
        public string ticket_no { get; set; }
        public string contact_id { get; set; }
        public List<string> gov_id { get; set; }
        public List<string> profile_pic { get; set; }
        public string approval_status_by { get; set; }
        public ApprovalTime approval_time { get; set; }
        public List<string> D8P1RkR3 { get; set; }
        public string ID_Number { get; set; }
        public List<string> ID_Type { get; set; }
        public List<string> Vehicle_Brand { get; set; }
        public List<string> Vehicle_Color { get; set; }
        public string Vehicle_Model { get; set; }
        public string Vehicle_Plate_No_ { get; set; }
        public string consent_form { get; set; }
        public string privacy_notice { get; set; }
    }

    public class ApprovalTime
    {
        public long sec { get; set; }
        public int usec { get; set; }
    }
}
