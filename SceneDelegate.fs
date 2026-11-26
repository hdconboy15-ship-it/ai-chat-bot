namespace iOSApp1

open UIKit
open Foundation
open ObjCBindings

[<Register(nameof SceneDelegate)>]
type SceneDelegate() =
    inherit UIResponder()
    interface IUIWindowSceneDelegate


    [<Export("window")>]
    member val Window : UIWindow | null = null with get, set

    [<Export("scene:willConnectToSession:options:")>]
    member this.WillConnect(scene: UIScene, session: UISceneSession, connectionOptions: UISceneConnectionOptions) =
        match scene with
        | :? UIWindowScene as windowScene ->
            if isNull this.Window then
                this.Window <- new UIWindow(windowScene)

            match this.Window with
            | null -> ()
            | window ->
                window.RootViewController <- new ChatViewController()
                window.MakeKeyAndVisible()
        | _ -> ()


    [<Export("sceneDidBecomeActive:")>]
    member _.DidBecomeActive(scene: UIScene) = ()

    [<Export("sceneWillResignActive:")>]
    member _.WillResignActive(scene: UIScene) = ()

    [<Export("sceneWillEnterForeground:")>]
    member _.WillEnterForeground(scene: UIScene) = ()

    [<Export("sceneDidEnterBackground:")>]
    member _.DidEnterBackground(scene: UIScene) = ()