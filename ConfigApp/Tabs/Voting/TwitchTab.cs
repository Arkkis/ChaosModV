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

            bool bitsState = state && (m_EnableBits?.IsChecked).GetValueOrDefault();
            if (m_BitsRandomEffectCost is not null)
                m_BitsRandomEffectCost.IsEnabled = bitsState;
            if (m_BitsMaxEffectsPerCheer is not null)
                m_BitsMaxEffectsPerCheer.IsEnabled = bitsState;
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

            PushRowSpacedPair("Enable effects from bits cheers", m_EnableBits = Utils.GenerateCommonCheckBox(),
                "A cheer of exactly an effect's \"Twitch Bits Cost\" (set in that effect's settings) triggers that effect.\n" +
                "Any other cheer buys random effects.\n" +
                "Only cheers in chat count, bits spent on Power-ups don't.\n" +
                "As the broadcaster, type !testbits <amount> in chat to simulate a cheer.");
            m_EnableBits.Click += (sender, eventArgs) =>
            {
                SetElementsEnabled((m_EnableTwitchVoting?.IsChecked).GetValueOrDefault());
            };
            PushRowSpacedPair("Bits per random effect (0 = off)", m_BitsRandomEffectCost = Utils.GenerateCommonNumericOnlyTextBox(),
                "Every full multiple buys one random effect, e.g. 50 bits at a cost of 10 gives 5 random effects.\n" +
                "An amount that matches an effect's own bits cost triggers that effect instead.");
            PopRow();

            PushRowSpacedPair("Max random effects per cheer (up to 100)", m_BitsMaxEffectsPerCheer = Utils.GenerateCommonNumericOnlyTextBox(),
                "Limits how many random effects a single cheer can trigger. 0 or more than 100 means 100.");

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
            {
                m_EnableBits.IsChecked = OptionsManager.VotingFile.ReadValue("TwitchBitsEnable", false);
                SetElementsEnabled((m_EnableTwitchVoting?.IsChecked).GetValueOrDefault());
            }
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
            // An empty box means 0 (off / default limit), not "fall back to the default value"
            OptionsManager.VotingFile.WriteValueAsInt("TwitchBitsRandomEffectCost",
                string.IsNullOrEmpty(m_BitsRandomEffectCost?.Text) ? "0" : m_BitsRandomEffectCost.Text);
            OptionsManager.VotingFile.WriteValueAsInt("TwitchBitsMaxEffectsPerCheer",
                string.IsNullOrEmpty(m_BitsMaxEffectsPerCheer?.Text) ? "0" : m_BitsMaxEffectsPerCheer.Text);
        }
    }
}
