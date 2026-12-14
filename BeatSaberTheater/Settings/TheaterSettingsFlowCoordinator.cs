using BeatSaberMarkupLanguage;
using HMUI;

namespace BeatSaberTheater.Settings;

public class TheaterSettingsFlowCoordinator : FlowCoordinator
{
    private TheaterSettingsViewController? _viewController;

    protected override void DidActivate(bool firstActivation, bool addedToHierarchy, bool screenSystemEnabling)
    {
        if (firstActivation)
        {
            _viewController = BeatSaberUI.CreateViewController<TheaterSettingsViewController>();
            SetTitle("Theater Settings");
            showBackButton = true;
        }

        if (addedToHierarchy) ProvideInitialViewControllers(_viewController!);
    }

    protected override void BackButtonWasPressed(ViewController viewController)
    {
        BeatSaberUI.MainFlowCoordinator.DismissFlowCoordinator(this);
    }
}