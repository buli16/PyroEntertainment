# Pyro Entertainment - Cross Promo - Plugin

## Description

The Video Cross Promotion plugin is designed for simplicity and flexibility, supporting Android, iOS, Web, and standalone builds. It allows users to set unique remote configurations for each platform, ensuring tailored functionality.
The plugin integrates seamlessly as middleware with other ad providers, enabling fallback ads if a cross-promotion ad isn’t available. A weighted system lets you control the likelihood of an ad being displayed and supports multiple cross-promotion campaigns in a single configuration file. You can adjust individual video weights to fine-tune ad priorities.
Use the plugin for interstitial or rewarded ads with customizable callbacks, rewarding players after completing an ad. Additionally, you can configure ad exposure times, setting how long players must watch before accessing a redirect link or closing the ad.

## How to use

Video Cross Promotion plugin uses a singleton prefab to load and manage your cross ads. Drag and drop the **Cross Promo Manager** prefab to your start scene. Note that the object will not be destroyed on scene change, as so, make sure you only add the **Cross Promo Manager** prefab to your game start scene. Select the prefab in your scene and go to the **Cross Promo Configuration Manager**.

At the **Cross Promo Configuration Manager** script you can add in the editor the url for the platforms you wish to export your game to. You can also use the Configuration section to define a local configuration that will be used as a fallback if the plugin cannot fetch your remote configuration. 

Video Cross Promotion plugin expects a json file as configuration that follows the structure shown bellow.

### Remote Configuration Structure:

```json
      {
            "Weight": 0.1, 
            "Videos": [
                  {
                    "Title": "Test Game 1",
                    "ButtonText": "Download", 
                    "FileName": "Name1",
                    "VideoUrl": "https://drive.google.com/uc?export=download&id=<YOUR_DRIVE_ASSET_ID>",
                    "RedirectUrl": "https://www.pyroentertainment.com",
                    "OverlayShowDelayInSeconds": 0,
                    "CloseShowDelayInSeconds": 3,
                    "VideoExtension": 0,
                    "Weight": 1
                  }
            ]
      }
```

* **Weight**: A float between 0 and 1. This is the chance of the plugin showing a promo being 0 - 0% and 1 - 100%.
* **Videos**: A list of video configurations for all promotions you want to show.

* **Title**: The title that will appear on the overlay panel. You should set this to your game title.
* **ButtonText**: The text that will appear on the redirect title (Download, Pre Order, ...).
* **FileName**: The name that will be used to locally store the asset if you change the name, it will force the plugin to download the video again.
* **VideoUrl**: The url for the video.
* **RedirectUrl**: The url to where the player will be redirected to when the player clicks on the redirect button.
* **OverlayShowDelayInSeconds**: The delay that the overlay panel will have before showing up to the player. Note: Overlay animation takes 2 seconds to complete.
* **CloseShowDelayInSeconds**: The delay used to display the ad close button to the player.
* **VideoExtension**: This is an enum with the following allowed types: [0 = mp4, 1 = mov, 2 = webm, 3 = m4v and 4 = avi]
* **Weight**: A float between 0 and 1. This is the chance that a video has to be shown. The sum of all videos should be 1.

### Integration:

The plugin will initialize automatically when the prefab is loaded. It will start by fetching the remote config. If the plugin cannot fetch the remote config it will use the local one. Thenit will fetch all videos defined in the used config and store them localy so everytime you want to show a cross promo the video will play right away. Only after everything is fetched the plugin is ready to be used. The plugin is only ready to use after his initialization. You can check if the plugin has already initialized by checking the ready flag.

```C#
Pyro.CrossPromoManager.Instance.IsReady
```

You can also assign a callback that will be called when the plugin is ready.

```C#
Pyro.CrossPromoManager.Instance.OnAdsLoadedCallback = CrossPromoIsReady;

void CrossPromoIsReady()
{
      //Implement here any logic you want to execute when plugin is ready
}
```

After the plugin is ready you can display your promotional videos any time by calling:

```C#
Pyro.CrossPromoManager.Instance.Show();
```

### Callbacks

Besides the callback **OnAdsLoadedCallback** mentioned above, the plugin provides other callbacks that can be used to allow extra control over the ads flow. 

**NoFillCallback**

You can subscribe to the **NoFillCallback** to know when the plugin did not provide any ad. This is controlled by the **Weight** attribute. As an example if the **Weight** is set to 0.1, then the plugin have a 10% chance of providing an ad and 90% of calling the **NoFillCallback**. This callback can be used to call other ad provider making you able to integarte the cross promo plugin in the ad logic already implemented.

```C#
Pyro.CrossPromoManager.Instance.NoFillCallback = NoFill;
void NoFill()
{
      //Implement here any logic you want to execute when plugin gives a NoFill
}
```

**OnPlayErrorCallback**

If there is an error when trying to play the selected video, the plugin will call the **OnPlayErrorCallback** assigned method. 
```C#
Pyro.CrossPromoManager.Instance.OnPlayErrorCallback = Error;
void Error()
{
      //Implement here any logic you want to execute when plugin could not play a video due to an error
}
```

**AdClickCallback**

When the player clicks on the redirect button the plugin will call the **AdClickCallback** assigned method. Note that the ad will not close until the user clicks on the close button. This callback can be usefull if you want to reward the player by accessing your redirect link.
```C#
Pyro.CrossPromoManager.Instance.AdClickCallback = Click;
void Click()
{
      //Implement here any logic you want to execute when the player clicks on the redirect button
}
```

**AdCloseCallback**

When the player clicks on the close button the plugin will call the **AdCloseCallback** assigned method. This callback can be used to give a reward to the player after they watch the cross promo.
```C#
Pyro.CrossPromoManager.Instance.AdCloseCallback = Close;
void Close()
{
      //Implement here any logic you want to execute when the player clicks on the close button
}
```

All of this callbacks should also be used to report analytics, allowing you to track how many cross ads were played and how many people accessed your redirect link.

## Support & Contact

We hope that this plugin helps managing your games portfolio. It was developed so we could manage our game portfolio and as so implemented in a flexible way. If you have any suggestion for improvement or bug report please reach us at:

info@pyroentertainment.com

We hope this helps!