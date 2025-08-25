using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    /// <summary>
    /// Container for all of the data that is retrieved from the server
    /// </summary>
    [Serializable]
    public class Database
    {
        public Database() { }

        public Database(
            string systemName,
            Guid systemGuid,
            long revisionNumber,
            Guid approvalUserGuid,
            DateTime approvalUserDate,
            bool allowRemoveAlarms,
            uint alarmCameraActionHoldOff,
            string interviewCaseNumberMask,
            bool allowFourViewWindows,
            Buildings buildings,
            CameraSystems cameraSystems,
            NVRs nvrs,
            Fusions fusions,
            NetworkNodes networkNodes,
            Users users,
            Groups groups,
            GlobalLocations globalLocations,
            ApplianceLocation applianceLocation,
            FolderLocations folderLocations,
            OdbcLocations odbcLocations,
            NTPServers nTPServers,
            EmailAddresses emailAddresses,
            SMTPSettings sMTPSettings,
            MapSettings mapSettings,
            AlarmSettings alarmSettings,
            AlarmScheduleProfile.AlarmScheduleProfiles alarmScheduleProfiles)
        {
            _systemName = systemName;
            _systemGuid = systemGuid;
            _revisionNumber = revisionNumber;
            _approvalUserGuid = approvalUserGuid;
            _approvalUserDate = approvalUserDate;
            _allowRemoveAlarms = allowRemoveAlarms;
            _alarmCameraActionHoldOff = alarmCameraActionHoldOff;
            _interviewCaseNumberMask = interviewCaseNumberMask;
            _allowFourViewWindows = allowFourViewWindows;
            _buildings = buildings;
            _cameraSystems = cameraSystems;
            _nVRs = nvrs;
            _fusions = fusions;
            _networkNodes = networkNodes;
            _users = users;
            _groups = groups;
            _globalLocations = globalLocations;
            _applianceLocation = applianceLocation;
            _folderLocations = folderLocations;
            _odbcLocations = odbcLocations;
            _nTPServers = nTPServers;
            _emailAddresses = emailAddresses;
            _sMTPSettings = sMTPSettings;
            _mapSettings = mapSettings;
            _alarmSettings = alarmSettings;
            _alarmScheduleProfiles = alarmScheduleProfiles;
        }

        /// <summary>
        /// Make all of the dictionaries for fast access.
        /// </summary>
        public void MakeDictionaries()
        {
            _users.MakeDictionaries();
            _cameraSystems.MakeDictionaries();
            _nVRs.MakeDictionaries(_cameraSystems);
            _fusions.MakeDictionaries(_cameraSystems);
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="database"></param>
        public Database(Database database)
        {
            _systemName = database.SystemName;
            _systemGuid = database._systemGuid;
            _revisionNumber = database._revisionNumber;
            _approvalUserGuid = database._approvalUserGuid;
            _approvalUserDate = database._approvalUserDate;
            _allowRemoveAlarms = database.AllowRemoveAlarms;
            _alarmCameraActionHoldOff = database._alarmCameraActionHoldOff;
            _interviewCaseNumberMask = database._interviewCaseNumberMask;
            _allowFourViewWindows = database._allowFourViewWindows;
            _buildings = new Buildings(database._buildings);
            _cameraSystems = new CameraSystems(database._cameraSystems);
            _nVRs = new NVRs(database._nVRs);
            _fusions = new Fusions(database._fusions);
            _networkNodes = new NetworkNodes(database._networkNodes);
            _users = new Users(database._users);
            _groups = new Groups(database._groups);
            _globalLocations = new GlobalLocations(database._globalLocations);
            _applianceLocation = new ApplianceLocation(database._applianceLocation);
            _folderLocations = new FolderLocations(database._folderLocations);
            _odbcLocations = new OdbcLocations(database._odbcLocations);
            _nTPServers = new NTPServers(database._nTPServers);
            _emailAddresses = new EmailAddresses(database._emailAddresses);
            _sMTPSettings = new SMTPSettings(database._sMTPSettings);
            _mapSettings = new MapSettings(database._mapSettings);
            _alarmSettings = new AlarmSettings(database._alarmSettings);
            _alarmScheduleProfiles = (AlarmScheduleProfile.AlarmScheduleProfiles) database._alarmScheduleProfiles.Clone();

            // once we make a copy, Make the dictionaries
            MakeDictionaries();
        }

        /// <summary>
        /// This function checks the password to see if it is valid.
        /// This was added here for two reasons.
        /// One, this class is where the password hashes are stored.
        /// Two, we need a way to verify the company password without having it visible in code.
        /// </summary>
        /// <param name="password">The password the user entered.</param>
        /// <returns></returns>
        public static bool CompanyPasswordCheck(string password)
        {
            return ("3BYC0+c3LEC5O3LP3YPc9T9o40ifUCL9" == Cryptography.HashEncrypt(password, Database.p, Database.s));
        }

        #region Properties

        public string SystemName
        {
            get { return _systemName; }
            set { _systemName = value; }
        }

        public Guid SystemGuid
        {
            get { return _systemGuid; }
            set { _systemGuid = value; }
        }

        public long RevisionNumber
        {
            get { return _revisionNumber; }
            set { _revisionNumber = value; }
        }

        public Guid ApprovalUserGuid
        {
            get { return _approvalUserGuid; }
            set { _approvalUserGuid = value; }
        }

        public DateTime ApprovalUserDate
        {
            get { return _approvalUserDate; }
            set { _approvalUserDate = value; }
        }

        public bool AllowRemoveAlarms
        {
            get { return _allowRemoveAlarms; }
            set { _allowRemoveAlarms = value; }
        }

        public uint AlarmCameraActionHoldOff
        {
            get { return _alarmCameraActionHoldOff; }
            set { _alarmCameraActionHoldOff = value; }
        }

        public string InterviewCaseNumberMask
        {
            get { return _interviewCaseNumberMask; }
            set { _interviewCaseNumberMask = value; }
        }

        public bool AllowFourViewWindows
        {
            get { return _allowFourViewWindows; }
            set { _allowFourViewWindows = value; }
        }

        public Buildings Buildings
        {
            get { return _buildings; }
            set { _buildings = value; }
        }

        public CameraSystems CameraSystems
        {
            get { return _cameraSystems; }
            set { _cameraSystems = value; }
        }

        public NVRs NVRs
        {
            get { return _nVRs; }
            set { _nVRs = value; }
        }

        public Fusions Fusions
        {
            get { return _fusions; }
            set { _fusions = value; }
        }

        public NetworkNodes NetworkNodes
        {
            get { return _networkNodes; }
            set { _networkNodes = value; }
        }

        public Users Users
        {
            get { return _users; }
            set { _users = value; }
        }

        public Groups Groups
        {
            get { return _groups; }
            set { _groups = value; }
        }

        public GlobalLocations GlobalLocations
        {
            get { return _globalLocations; }
            set { _globalLocations = value; }
        }

        public ApplianceLocation ApplianceLocation
        {
            get { return _applianceLocation; }
            set { _applianceLocation = value; }
        }

        public FolderLocations FolderLocations
        {
            get { return _folderLocations; }
            set { _folderLocations = value; }
        }

        public OdbcLocations OdbcLocations
        {
            get { return _odbcLocations; }
            set { _odbcLocations = value; }
        }

        public NTPServers NTPServers
        {
            get { return _nTPServers; }
            set { _nTPServers = value; }
        }

        public EmailAddresses EmailAddresses
        {
            get { return _emailAddresses; }
            set { _emailAddresses = value; }
        }

        public SMTPSettings SMTPSettings
        {
            get { return _sMTPSettings; }
            set { _sMTPSettings = value; }
        }

        public MapSettings MapSettings
        {
            get { return _mapSettings; }
            set { _mapSettings = value; }
        }

        public AlarmSettings AlarmSettings
        {
            get { return _alarmSettings; }
            set { _alarmSettings = value; }
        }

        public AlarmScheduleProfile.AlarmScheduleProfiles AlarmScheduleProfiles
        {
            get { return _alarmScheduleProfiles; }
            set 
            {
                _alarmScheduleProfiles = value;
                // should have at least 15 alarm profiles
                if (_alarmScheduleProfiles.AlarmScheduleProfileArray.Count < 15)
                {
                    // if we do not have 15 then add more empty alarm schedule profiles until we have 15
                    for (int i = _alarmScheduleProfiles.AlarmScheduleProfileArray.Count; i < 15; i++)
                        _alarmScheduleProfiles.AlarmScheduleProfileArray.Add(null);
                }
            }
        }

        #endregion

        #region Private

        private string _systemName = "";
        private Guid _systemGuid = Guid.NewGuid();
        private long _revisionNumber = 0;
        private Guid _approvalUserGuid = Guid.Empty;
        private DateTime _approvalUserDate = DateTime.MinValue;
        private bool _allowRemoveAlarms = true;
        private uint _alarmCameraActionHoldOff = 0;
        private string _interviewCaseNumberMask = "00-000000";
        private bool _allowFourViewWindows = false;
        private Buildings _buildings = new Buildings();
        private CameraSystems _cameraSystems = new CameraSystems();
        private NVRs _nVRs = new NVRs();
        private Fusions _fusions = new Fusions();
        private NetworkNodes _networkNodes = new NetworkNodes();
        private Users _users = new Users();
        private Groups _groups = new Groups();
        private GlobalLocations _globalLocations = new GlobalLocations();
        private ApplianceLocation _applianceLocation = new ApplianceLocation();
        private FolderLocations _folderLocations = new FolderLocations();
        private OdbcLocations _odbcLocations = new OdbcLocations();
        private NTPServers _nTPServers = new NTPServers();
        private EmailAddresses _emailAddresses = new EmailAddresses();
        private SMTPSettings _sMTPSettings = new SMTPSettings();
        private MapSettings _mapSettings = new MapSettings();
        private AlarmSettings _alarmSettings = new AlarmSettings();
        private AlarmScheduleProfile.AlarmScheduleProfiles _alarmScheduleProfiles = new AlarmScheduleProfile.AlarmScheduleProfiles(15);

        // hash encryption values
        internal static byte[] p = { 59, 62, 84, 86, 158, 40, 147, 252, 246, 239, 245, 164, 9, 99, 28, 37, 21, 53, 123 };
        internal static byte[] s = { 53, 188, 154, 212, 168, 114, 135, 104, 139, 181, 107, 149, 97 };

        #endregion
    }
}
