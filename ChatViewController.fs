namespace iOSApp1

open System
open UIKit
open Foundation
open CoreGraphics

[<Register(nameof ChatViewController)>]
type ChatViewController() =
    inherit UIViewController()

    let mutable nextY = 0f

    [<DefaultValue>]
    val mutable scroll : UIScrollView

    [<DefaultValue>]
    val mutable input : UITextField

    [<DefaultValue>]
    val mutable inputContainer : UIView

    member private this.AddBubble(text: string, isUser: bool) =
        let width = float32 this.View.Bounds.Width
        let bubbleWidth = min (width - 64f) (if text.Length > 42 then 280f else 220f)
        let bubbleHeight = if text.Length > 42 then 72f else 58f
        let x = if isUser then width - bubbleWidth - 20f else 20f

        let bubble = new UIView(CGRect(x, nextY, bubbleWidth, bubbleHeight))
        bubble.Layer.CornerRadius <- 18f
        bubble.Layer.MasksToBounds <- true

        if isUser then
            bubble.BackgroundColor <- UIColor.SystemIndigo
        else
            bubble.BackgroundColor <- UIColor.SecondarySystemBackground

        let label = new UILabel(
            CGRect(14f, 10f, (bubbleWidth - 28f), (bubbleHeight - 20f)),
            Text = text,
            Font = UIFont.SystemFontOfSize(15),
            Lines = 0,
            LineBreakMode = UILineBreakMode.WordWrap,
            TextColor = if isUser then UIColor.White else UIColor.Label
        )
        bubble.AddSubview(label)
        this.scroll.AddSubview(bubble)
        nextY <- nextY + bubbleHeight + 12f

        this.scroll.ContentSize <- CGSize(width, (nextY + 20f))
        let bottom = max 0f (nextY - (float32 this.scroll.Bounds.Height - 20f))
        this.scroll.SetContentOffset(CGPoint(0, bottom), true)

    member private this.Answer(text: string) =
        let lower = text.ToLowerInvariant()
        let reply =
            if lower.Contains("plan") then
                "I can turn that into a clear 3-step plan: define the goal, build the first version, then review and improve it."
            elif lower.Contains("idea") then
                "Try a focused AI assistant that learns a team's documentation, then answers questions with sources and suggested actions."
            elif lower.Contains("hello") || lower.Contains("hi") then
                "Hello! Tell me what you are working on, and I will help you think it through."
            elif lower.Contains("help") then
                "I can help with writing, planning, brainstorming, research summaries, code explanations, and everyday questions."
            else
                "That makes sense. I would start by defining the desired outcome, identifying the main constraint, and choosing one small next step."
        this.AddBubble(reply, false)

    member private this.Send() =
        match this.input.Text with
        | null -> ()
        | text when String.IsNullOrWhiteSpace(text) -> ()
        | text ->
            this.input.ResignFirstResponder() |> ignore
            this.input.Text <- String.Empty
            this.AddBubble(text.Trim(), true)
            this.Answer(text.Trim())

    member private this.SendSuggestion(text: string) =
        this.input.Text <- text
        this.Send()

    override this.ViewDidLoad() =
        base.ViewDidLoad()

        match this.View with
        | null -> ()
        | view ->
            view.BackgroundColor <- UIColor.SystemBackground

            let width = float32 view.Bounds.Width
            let height = float32 view.Bounds.Height

            let header = new UIView(CGRect(0f, 0f, width, 116f))
            header.BackgroundColor <- UIColor.SystemBackground
            view.AddSubview(header)

            let menu = new UILabel(
                CGRect(20f, 52f, 36f, 36f),
                BackgroundColor = UIColor.SecondarySystemBackground,
                Text = "N",
                TextAlignment = UITextAlignment.Center,
                Font = UIFont.BoldSystemFontOfSize(14),
                TextColor = UIColor.Label
            )
            menu.Layer.CornerRadius <- 18f
            menu.Layer.MasksToBounds <- true
            header.AddSubview(menu)

            let title = new UILabel(
                CGRect(68f, 48f, 180f, 26f),
                Text = "Nova",
                Font = UIFont.BoldSystemFontOfSize(18),
                TextColor = UIColor.Label
            )
            header.AddSubview(title)

            let status = new UILabel(
                CGRect(68f, 72f, 180f, 18f),
                Text = "AI assistant  •  Online",
                Font = UIFont.SystemFontOfSize(12),
                TextColor = UIColor.SecondaryLabel
            )
            header.AddSubview(status)

            let newChat = UIButton.FromType(UIButtonType.System)
            newChat.Frame <- CGRect((width - 54f), 52f, 34f, 34f)
            newChat.SetTitle("+", UIControlState.Normal)
            newChat.TitleLabel.Font <- UIFont.BoldSystemFontOfSize(24)
            newChat.BackgroundColor <- UIColor.SecondarySystemBackground
            newChat.Layer.CornerRadius <- 17f
            header.AddSubview(newChat)

            this.scroll <- new UIScrollView(CGRect(0f, 116f, width, (height - 196f)), ShowsVerticalScrollIndicator = false)
            this.scroll.AutoresizingMask <- UIViewAutoresizing.FlexibleWidth ||| UIViewAutoresizing.FlexibleHeight
            view.AddSubview(this.scroll)

            nextY <- 8f
            this.AddBubble("Hi, I'm Nova. What can I help you create, plan, or understand today?", false)

            let suggestionY = 94f
            let suggestions = [| "Plan a project"; "Give me ideas"; "Help me write" |]
            let mutable suggestionX = 20f
            for suggestion in suggestions do
                let chipWidth = float32 (suggestion.Length * 8 + 28)
                let chip = UIButton.FromType(UIButtonType.System)
                chip.Frame <- CGRect(suggestionX, suggestionY, chipWidth, 36f)
                chip.SetTitle(suggestion, UIControlState.Normal)
                chip.SetTitleColor(UIColor.SystemIndigo, UIControlState.Normal)
                chip.TitleLabel.Font <- UIFont.BoldSystemFontOfSize(12)
                chip.BackgroundColor <- UIColor.SystemIndigo.ColorWithAlpha(0.10f)
                chip.Layer.CornerRadius <- 18f
                chip.TouchUpInside.Add(fun _ -> this.SendSuggestion(suggestion))
                this.scroll.AddSubview(chip)
                suggestionX <- suggestionX + chipWidth + 8f
            nextY <- nextY + 52f

            this.inputContainer <- new UIView(CGRect(12f, (height - 68f), (width - 24f), 54f))
            this.inputContainer.BackgroundColor <- UIColor.SecondarySystemBackground
            this.inputContainer.Layer.CornerRadius <- 27f
            view.AddSubview(this.inputContainer)

            this.input <- new UITextField(CGRect(18f, 7f, (width - 92f), 40f))
            this.input.Placeholder <- "Message Nova..."
            this.input.Font <- UIFont.SystemFontOfSize(15)
            this.input.ReturnKeyType <- UIReturnKeyType.Send
            this.inputContainer.AddSubview(this.input)

            let send = UIButton.FromType(UIButtonType.System)
            send.Frame <- CGRect((width - 72f), 7f, 40f, 40f)
            send.SetTitle("↑", UIControlState.Normal)
            send.SetTitleColor(UIColor.White, UIControlState.Normal)
            send.TitleLabel.Font <- UIFont.BoldSystemFontOfSize(22)
            send.BackgroundColor <- UIColor.SystemIndigo
            send.Layer.CornerRadius <- 20f
            send.TouchUpInside.Add(fun _ -> this.Send())
            this.inputContainer.AddSubview(send)

            this.input.ShouldReturn <- fun field ->
                this.Send()
                false
