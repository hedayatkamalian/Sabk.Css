namespace Sabk.Css.Tests.Declarations;

public class BackgroundTests
{
    [Fact]
    public void BackgroundImage_Should_Has_Correct_Output()
    {
        var backgroundImage = new BackgroundImage();

        backgroundImage.SetValue(new FunctionValue<BackgroundImageFunctions>(BackgroundImageFunctions.url, "\"path/image.png\""));
        backgroundImage.ToString().ShouldBe("background-image : url(\"path/image.png\");");

        backgroundImage.SetValue("/imagepath/file.jpeg");
        backgroundImage.ToString().ShouldBe("background-image : url(\"/imagepath/file.jpeg\");");

        backgroundImage.SetValue(new string[] { "/imagepath/first.jpeg", "/imagepath/second.jpeg" });
        backgroundImage.ToString().ShouldBe("background-image : url(\"/imagepath/first.jpeg\"), url(\"/imagepath/second.jpeg\");");

    }

    [Fact]
    public void BackgroundColor_Should_Has_Correct_Output()
    {
        var backgroundColor = new BackgroundColor();
        backgroundColor.SetValue(CssColorValues.blue);
        backgroundColor.ToString().ShouldBe("background-color : blue;");

        backgroundColor.SetValue(new RgbColorValue("aabbcc"));
        backgroundColor.ToString().ShouldBe("background-color : #aabbcc;");

        backgroundColor.SetValue(new RgbColorValue(255, 255, 255));
        backgroundColor.ToString().ShouldBe("background-color : #ffffff;");

    }

    [Fact]
    public void BackgroundOrigin_Should_Has_Correct_Output()
    {
        var backgroundOrigin = new BackgroundOrigin();
        backgroundOrigin.SetValue(BackgroundOriginValues.border_box);

        backgroundOrigin.ToString().ShouldBe("background-origin : border-box;");
    }

    [Fact]
    public void BackgroundPosition_Should_Has_Correct_Output()
    {
        var backgroundPosition = new BackgroundPosition();

        backgroundPosition.SetValue(BackgroundPositionXValues.left, BackgroundPositionYValues.bottom);
        backgroundPosition.ToString().ShouldBe("background-position : left bottom;");

        backgroundPosition.SetValue(new PercentValue(20), new PercentValue(30));
        backgroundPosition.ToString().ShouldBe("background-position : 20% 30%;");
    }

    [Fact]
    public void BackgroundPositionX_Should_Has_Correct_Output()
    {
        var backgroundPositionX = new BackgroundPositionX();
        backgroundPositionX.SetValue(BackgroundPositionXValues.right);
        backgroundPositionX.ToString().ShouldBe("background-position-x : right;");
    }

    [Fact]
    public void BackgroundPositionY_Should_Has_Correct_Output()
    {
        var backgroundPositionY = new BackgroundPositionY();
        backgroundPositionY.SetValue(BackgroundPositionYValues.top);
        backgroundPositionY.ToString().ShouldBe("background-position-y : top;");
    }

    [Fact]
    public void BackgroundRepeat_Should_Has_Correct_Output()
    {
        var backgroundRepeat = new BackgroundRepeat();
        backgroundRepeat.SetValue(BackgroundRepeatValues.repeat_x);
        backgroundRepeat.ToString().ShouldBe("background-repeat : repeat-x;");
    }


    [Fact]
    public void BackgroundSize_Should_Has_Correct_Output()
    {
        var backgroundSize = new BackgroundSize();
        backgroundSize.SetValue(BackgroundSizeValues.cover);
        backgroundSize.ToString().ShouldBe("background-size : cover;");

        backgroundSize.SetValue(new NumeralLengthValue(10, LengthUnits.px));
        backgroundSize.ToString().ShouldBe("background-size : 10px;");

        backgroundSize.SetValue(new PercentValue(50), new PercentValue(80));
        backgroundSize.ToString().ShouldBe("background-size : 50% 80%;");
    }

    [Fact]
    public void BackgroundClip_Should_Has_Correct_Output()
    {
        var backgroundClip = new BackgroundClip();
        backgroundClip.SetValue(BackgroundClipValues.padding_box);
        backgroundClip.ToString().ShouldBe("background-clip : padding-box;");
    }

    [Fact]
    public void BackgroundAttachment_Should_Has_Correct_Output()
    {
        var backgroundAttachment = new BackgroundAttachment();
        backgroundAttachment.SetValue(BackgroundAttachmentValues.scroll);
        backgroundAttachment.ToString().ShouldBe("background-attachment : scroll;");
    }

    [Fact]
    public void BackgroundBlendMode_Should_Has_Correct_Output()
    {
        var backgroundBlendMode = new BackgroundBlendMode();
        backgroundBlendMode.SetValue(BackgroundBlendModeValues.luminosity);
        backgroundBlendMode.ToString().ShouldBe("background-blend-mode : luminosity;");
    }


    [Fact]
    public void Background_Should_Has_Correct_Output()
    {
        var background = new Background();
        background.Color.SetValue(CssColorValues.yellowgreen);
        background.Image.SetValue("path/first.jpg");
        background.Position.SetValue(BackgroundPositionXValues.left);
        background.Size.SetValue(new NumeralLengthValue(100, LengthUnits.px), new NumeralLengthValue(120, LengthUnits.px));


        background.ToString().ShouldBe("background : yellowgreen url(\"path/first.jpg\") left /100px 120px;");
    }

    [Fact]
    public void Filter_Should_Has_Correct_Output()
    {
        var filter = AllDeclarations.Filter;
        filter.SetValue(new FunctionValue<FilterFunctions>(FilterFunctions.grayscale , PercentValue.Make(20)));
        filter.ToString().ShouldBe("filter : grayscale(20%);");

        filter.SetValue(new FunctionValue<FilterFunctions>(FilterFunctions.blur, NumeralLengthValue.Pixel(34)));
        filter.ToString().ShouldBe("filter : blur(34px);");

    }

    [Fact]
    public void Filter_None_Should_Has_Correct_Output()
    {
        AllDeclarations.Filter.SetNone().ToString().ShouldBe("filter : none;");
    }

    [Fact]
    public void BackgroundImage_New_Functions_Should_Has_Correct_Output()
    {
        AllDeclarations.BackgroundImage.SetValue(new FunctionValue<BackgroundImageFunctions>(BackgroundImageFunctions.repeating_radial_gradient, "circle", "red 0 5px", "white 5px 10px")).ToString()
            .ShouldBe("background-image : repeating-radial-gradient(circle, red 0 5px, white 5px 10px);");
        AllDeclarations.BackgroundImage.SetValue(new FunctionValue<BackgroundImageFunctions>(BackgroundImageFunctions.repeating_conic_gradient, "red 0 15deg", "white 15deg 30deg")).ToString()
            .ShouldBe("background-image : repeating-conic-gradient(red 0 15deg, white 15deg 30deg);");
        AllDeclarations.BackgroundImage.SetValue(new FunctionValue<BackgroundImageFunctions>(BackgroundImageFunctions.image_set, "\"a.png\" 1x", "\"a@2x.png\" 2x")).ToString()
            .ShouldBe("background-image : image-set(\"a.png\" 1x, \"a@2x.png\" 2x);");
        AllDeclarations.BackgroundImage.SetValue(new FunctionValue<BackgroundImageFunctions>(BackgroundImageFunctions.cross_fade, "url(a.png) 25%", "url(b.png)")).ToString()
            .ShouldBe("background-image : cross-fade(url(a.png) 25%, url(b.png));");
    }
}
