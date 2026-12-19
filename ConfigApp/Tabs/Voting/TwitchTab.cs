using System.Windows;
using System.Windows.Controls;

namespace ConfigApp.Tabs.Voting
{
    public class TwitchTab : Tab
    {
        private CheckBox? m_EnableTwitchVoting = null;
        private TextBox? m_ChannelName = null;
        private TextBox? m_UserName = null;
        private PasswordBox? m_Token = null;
        private CheckBox? m_EnableBits = null;
        private TextBox? m_BitsRandomEffectCost = null;
        private TextBox? m_BitsMaxEffectsPerCheer = null;

        private void SetElementsEnabled(bool state)
        {
            if (m_ChannelName is not null)
                m_ChannelName.IsEnabled = state;
            if (m_UserName is not null)
                m_UserName.IsEnabled = state;
            if (m_Token is not null)
                m_Token.IsEnabled = state;
            if (m_EnableBits is not null)
                m_EnableBits.IsEnabled = state;
            if (m_BitsRandomEffectCost is not null)
                m_BitsRandomEffectCost.IsEnabled = state;
            if (m_BitsMaxEffectsPerCheer is not null)
                m_BitsMaxEffectsPerCheer.IsEnabled = state;
        }

        protected override void InitContent()
        {
            PushNewColumn(new GridLength(340f));
            PushNewColumn(new GridLength(10f));
            PushNewColumn(new GridLength(150f));
            PushNewColumn(new GridLength(250f));
            PushNewColumn(new GridLength(10f));
            PushNewColumn(new GridLength());

            PushRowEmpty();
            PushRowEmpty();
            PushRowEmpty();
            m_EnableTwitchVoting = new CheckBox()
            {
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
                Content = "Enable Twitch Voting"
            };
            m_EnableTwitchVoting.Click += (sender, eventArgs) =>
            {
                SetElementsEnabled(m_EnableTwitchVoting.IsChecked.GetValueOrDefault());
            };
            PushRowElement(m_EnableTwitchVoting);
            PopRow();

            PushRowSpacedPair("Channel Name", m_ChannelName = new TextBox()
            {
                Width = 120f,
                Height = 20f
            });
            PushRowSpacedPair("Username", m_UserName = new TextBox()
            {
                Width = 120f,
                Height = 20f
            });
            PopRow();

            PushRowSpacedPair("OAuth Token", m_Token = new PasswordBox()
            {
                Width = 120f,
                Height = 20f
            });
            PopRow();

            PushRowSpacedPair("Enable effects from bits cheers",
                m_EnableBits = Utils.GenerateCommonCheckBox());
            PushRowSpacedPair("Bits per random effect (0 = off)", m_BitsRandomEffectCost = Utils.GenerateCommonNumericOnlyTextBox());
            PopRow();

            PushRowSpacedPair("Max random effects per cheer (0 = no limit)", m_BitsMaxEffectsPerCheer = Utils.GenerateCommonNumericOnlyTextBox());

            SetElementsEnabled(false);
        }

        public override void OnLoadValues()
        {
            if (m_EnableTwitchVoting is not null)
            {
                m_EnableTwitchVoting.IsChecked = OptionsManager.VotingFile.ReadValue("EnableVotingTwitch", false);
                SetElementsEnabled(m_EnableTwitchVoting.IsChecked.GetValueOrDefault());
            }
            if (m_ChannelName is not null)
                m_ChannelName.Text = OptionsManager.VotingFile.ReadValue<string>("TwitchChannelName");
            if (m_UserName is not null)
                m_UserName.Text = OptionsManager.VotingFile.ReadValue<string>("TwitchUserName");
            if (m_Token is not null)
                m_Token.Password = OptionsManager.VotingFile.ReadValue<string>("TwitchChannelOAuth");
            if (m_EnableBits is not null)
                m_EnableBits.IsChecked = OptionsManager.VotingFile.ReadValue("TwitchBitsEnable", false);
            if (m_BitsRandomEffectCost is not null)
                m_BitsRandomEffectCost.Text = $"{OptionsManager.VotingFile.ReadValue("TwitchBitsRandomEffectCost", 100)}";
            if (m_BitsMaxEffectsPerCheer is not null)
                m_BitsMaxEffectsPerCheer.Text = $"{OptionsManager.VotingFile.ReadValue("TwitchBitsMaxEffectsPerCheer", 20)}";
        }

        public override void OnSaveValues()
        {
            OptionsManager.VotingFile.WriteValue("EnableVotingTwitch", m_EnableTwitchVoting?.IsChecked);
            OptionsManager.VotingFile.WriteValue("TwitchChannelName", m_ChannelName?.Text);
            OptionsManager.VotingFile.WriteValue("TwitchUserName", m_UserName?.Text);
            OptionsManager.VotingFile.WriteValue("TwitchChannelOAuth", m_Token?.Password);
            OptionsManager.VotingFile.WriteValue("TwitchBitsEnable", m_EnableBits?.IsChecked);
            OptionsManager.VotingFile.WriteValueAsInt("TwitchBitsRandomEffectCost", m_BitsRandomEffectCost?.Text);
            OptionsManager.VotingFile.WriteValueAsInt("TwitchBitsMaxEffectsPerCheer", m_BitsMaxEffectsPerCheer?.Text);
        }
    }
}
