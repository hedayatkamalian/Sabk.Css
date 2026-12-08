using Sabk.Css.Declarations.Definitions.Animations;
using Sabk.Css.Declarations.Definitions.Backgrounds;
using Sabk.Css.Declarations.Definitions.Borders.Bottoms;
using Sabk.Css.Declarations.Definitions.Borders.Lefts;
using Sabk.Css.Declarations.Definitions.Borders.Rights;
using Sabk.Css.Declarations.Definitions.Borders.Tops;
using Sabk.Css.Declarations.Definitions.Color;
using Sabk.Css.Declarations.Definitions.Display;
using Sabk.Css.Declarations.Definitions.Flexes;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Declarations.Definitions.Fonts;
using Sabk.Css.Declarations.Definitions.Grids;
using Sabk.Css.Declarations.Definitions.Interaction;
using Sabk.Css.Declarations.Definitions.Lists;
using Sabk.Css.Declarations.Definitions.Margins;
using Sabk.Css.Declarations.Definitions.Outlines;
using Sabk.Css.Declarations.Definitions.Paddings;
using Sabk.Css.Declarations.Definitions.Positions;
using Sabk.Css.Declarations.Definitions.Sizes;
using Sabk.Css.Declarations.Definitions.Texts.Decorations;
using Sabk.Css.Declarations.Definitions.Texts.Directions;
using Sabk.Css.Declarations.Definitions.Texts.LetterSpacing;
using Sabk.Css.Declarations.Definitions.Texts.LineHeights;
using Sabk.Css.Declarations.Definitions.Texts.TextAligns;
using Sabk.Css.Declarations.Definitions.Texts.Transform;
using Sabk.Css.Declarations.Definitions.Texts.WhiteSpaces;
using Sabk.Css.Declarations.Definitions.Transitions;
using Sabk.Css.Declarations.Shorthands;
using Sabk.Css.Declarations.Shorthands.Borders;
using Sabk.Css.Values.Constants.Displays;

namespace Sabk.Css.Declarations
{
    public static class AllDeclarations
    {
        public static AlignContent AlignContent { get { return new AlignContent(); } }
        public static AlignItems AlignItems { get { return new AlignItems(); } }
        public static AlignSelf AlignSelf { get { return new AlignSelf(); } }
        public static AnimationComposition AnimationComposition { get { return new AnimationComposition(); } }
        public static AnimationDelay AnimationDelay { get { return new AnimationDelay(); } }
        public static AnimationDirection AnimationDirection { get { return new AnimationDirection(); } }
        public static AnimationDuration AnimationDuration { get { return new AnimationDuration(); } }
        public static AnimationFillMode AnimationFillMode { get { return new AnimationFillMode(); } }
        public static AnimationIterationCount AnimationIterationCount { get { return new AnimationIterationCount(); } }
        public static AnimationName AnimationName { get { return new AnimationName(); } }
        public static AnimationPlayState AnimationPlayState { get { return new AnimationPlayState(); } }
        public static AnimationTimeline AnimationTimeline { get { return new AnimationTimeline(); } }
        public static AnimationTimingFunction AnimationTimingFunction { get { return new AnimationTimingFunction(); } }
        public static AspectRatio AspectRatio { get { return new AspectRatio(); } }

        public static Background Background { get { return new Background(); } }
        public static BackgroundAttachment BackgroundAttachment { get { return new BackgroundAttachment(); } }
        public static BackgroundBlendMode BackgroundBlendMode { get { return new BackgroundBlendMode(); } }
        public static BackgroundClip BackgroundClip { get { return new BackgroundClip(); } }
        public static BackgroundColor BackgroundColor { get { return new BackgroundColor(); } }
        public static BackgroundImage BackgroundImage { get { return new BackgroundImage(); } }
        public static BackgroundOrigin BackgroundOrigin { get { return new BackgroundOrigin(); } }
        public static BackgroundPosition BackgroundPosition { get { return new BackgroundPosition(); } }
        public static BackgroundPositionX BackgroundPositionX { get { return new BackgroundPositionX(); } }
        public static BackgroundPositionY BackgroundPositionY { get { return new BackgroundPositionY(); } }
        public static BackgroundRepeat BackgroundRepeat { get { return new BackgroundRepeat(); } }
        public static BackgroundSize BackgroundSize { get { return new BackgroundSize(); } }

        public static Border Border { get { return new Border(); } }
        public static BorderBottom BorderBottom { get { return new BorderBottom(); } }
        public static BorderBottomColor BorderBottomColor { get { return new BorderBottomColor(); } }
        public static BorderBottomLeftRadius BorderBottomLeftRadius { get { return new BorderBottomLeftRadius(); } }
        public static BorderBottomRightRadius BorderBottomRightRadius { get { return new BorderBottomRightRadius(); } }
        public static BorderBottomStyle BorderBottomStyle { get { return new BorderBottomStyle(); } }
        public static BorderBottomWidth BorderBottomWidth { get { return new BorderBottomWidth(); } }
        public static BorderColor BorderColor { get { return new BorderColor(); } }
        public static BorderLeft BorderLeft { get { return new BorderLeft(); } }
        public static BorderLeftColor BorderLeftColor { get { return new BorderLeftColor(); } }
        public static BorderLeftStyle BorderLeftStyle { get { return new BorderLeftStyle(); } }
        public static BorderLeftWidth BorderLeftWidth { get { return new BorderLeftWidth(); } }
        public static BorderRadius BorderRadius { get { return new BorderRadius(); } }
        public static BorderRight BorderRight { get { return new BorderRight(); } }
        public static BorderRightColor BorderRightColor { get { return new BorderRightColor(); } }
        public static BorderRightStyle BorderRightStyle { get { return new BorderRightStyle(); } }
        public static BorderRightWidth BorderRightWidth { get { return new BorderRightWidth(); } }
        public static BorderStyle BorderStyle { get { return new BorderStyle(); } }
        public static BorderTop BorderTop { get { return new BorderTop(); } }
        public static BorderTopColor BorderTopColor { get { return new BorderTopColor(); } }
        public static BorderTopLeftRadius BorderTopLeftRadius { get { return new BorderTopLeftRadius(); } }
        public static BorderTopRightRadius BorderTopRightRadius { get { return new BorderTopRightRadius(); } }
        public static BorderTopStyle BorderTopStyle { get { return new BorderTopStyle(); } }
        public static BorderTopWidth BorderTopWidth { get { return new BorderTopWidth(); } }
        public static BorderWidth BorderWidth { get { return new BorderWidth(); } }
        public static Bottom Bottom { get { return new Bottom(); } }
        public static BoxSizing BoxSizing { get { return new BoxSizing(); } }

        public static Color Color { get { return new Color(); } }
        public static ColumnGap ColumnGap { get { return new ColumnGap(); } }
        public static Content Content { get { return new Content(); } }
        public static CounterIncrement CounterIncrement { get { return new CounterIncrement(); } }
        public static Cursor Cursor { get { return new Cursor(); } }
        public static CustomProperty CustomProperty(string name) { return new CustomProperty(name); }

        public static Direction Direction { get { return new Direction(); } }
        public static Display Display { get { return new Display(); } }

        public static Filter Filter { get { return new Filter(); } }
        public static FlexBasis FlexBasis { get { return new FlexBasis(); } }
        public static FlexDirection FlexDirection { get { return new FlexDirection(); } }
        public static FlexGrow FlexGrow { get { return new FlexGrow(); } }
        public static FlexShrink FlexShrink { get { return new FlexShrink(); } }
        public static FlexWrap FlexWrap { get { return new FlexWrap(); } }
        public static Font Font { get { return new Font(); } }
        public static FontFamily FontFamily { get { return new FontFamily(); } }
        public static FontSize FontSize { get { return new FontSize(); } }
        public static FontStyle FontStyle { get { return new FontStyle(); } }
        public static FontVariant FontVariant { get { return new FontVariant(); } }
        public static FontWeight FontWeight { get { return new FontWeight(); } }

        public static Gap Gap { get { return new Gap(); } }
        public static GridAutoFlow GridAutoFlow { get { return new GridAutoFlow(); } }
        public static GridColumnEnd GridColumnEnd { get { return new GridColumnEnd(); } }
        public static GridColumnStart GridColumnStart { get { return new GridColumnStart(); } }
        public static GridRowEnd GridRowEnd { get { return new GridRowEnd(); } }
        public static GridRowStart GridRowStart { get { return new GridRowStart(); } }

        public static Height Height { get { return new Height(); } }

        public static JustifyContent JustifyContent { get { return new JustifyContent(); } }
        public static JustifyItems JustifyItems { get { return new JustifyItems(); } }
        public static JustifySelf JustifySelf { get { return new JustifySelf(); } }


        public static Left Left { get { return new Left(); } }
        public static LetterSpacing LetterSpacing { get { return new LetterSpacing(); } }
        public static LineHeight LineHeight { get { return new LineHeight(); } }
        public static ListStylePosition ListStylePosition { get { return new ListStylePosition(); } }
        public static ListStyleType ListStyleType { get { return new ListStyleType(); } }

        public static Margin Margin { get { return new Margin(); } }
        public static MarginBottom MarginBottom { get { return new MarginBottom(); } }
        public static MarginLeft MarginLeft { get { return new MarginLeft(); } }
        public static MarginRight MarginRight { get { return new MarginRight(); } }
        public static MarginTop MarginTop { get { return new MarginTop(); } }
        public static MaxHeight MaxHeight { get { return new MaxHeight(); } }
        public static MaxWidth MaxWidth { get { return new MaxWidth(); } }
        public static MinHeight MinHeight { get { return new MinHeight(); } }
        public static MinWidth MinWidth { get { return new MinWidth(); } }
        public static MixBlendMode MixBlendMode { get { return new MixBlendMode(); } }

        public static Opacity Opacity { get { return new Opacity(); } }
        public static Order Order { get { return new Order(); } }
        public static OutlineColor OutlineColor { get { return new OutlineColor(); } }
        public static OutlineOffset OutlineOffset { get { return new OutlineOffset(); } }
        public static OutlineStyle OutlineStyle { get { return new OutlineStyle(); } }
        public static OutlineWidth OutlineWidth { get { return new OutlineWidth(); } }
        public static Overflow Overflow { get { return new Overflow(); } }
        public static OverflowX OverflowX { get { return new OverflowX(); } }
        public static OverflowY OverflowY { get { return new OverflowY(); } }


        public static Padding Padding { get { return new Padding(); } }
        public static PaddingBottom PaddingBottom { get { return new PaddingBottom(); } }
        public static PaddingLeft PaddingLeft { get { return new PaddingLeft(); } }
        public static PaddingRight PaddingRight { get { return new PaddingRight(); } }
        public static PaddingTop PaddingTop { get { return new PaddingTop(); } }
        public static Position Position { get { return new Position(); } }


        public static Right Right { get { return new Right(); } }
        public static RowGap RowGap { get { return new RowGap(); } }

        public static TextAlign TextAlign { get { return new TextAlign(); } }
        public static TextDecorationColor TextDecorationColor { get { return new TextDecorationColor(); } }
        public static TextDecorationLine TextDecorationLine { get { return new TextDecorationLine(); } }
        public static TextDecorationStyle TextDecorationStyle { get { return new TextDecorationStyle(); } }
        public static TextDecorationThickness TextDecorationThickness { get { return new TextDecorationThickness(); } }
        public static TextTransform TextTransform { get { return new TextTransform(); } }
        public static Top Top { get { return new Top(); } }
        public static Transform Transform { get { return new Transform(); } }
        public static TransitionBehavior TransitionBehavior { get { return new TransitionBehavior(); } }
        public static TransitionDelay TransitionDelay { get { return new TransitionDelay(); } }
        public static TransitionDuration TransitionDuration { get { return new TransitionDuration(); } }
        public static TransitionProperty TransitionProperty { get { return new TransitionProperty(); } }
        public static TransitionTimingFunction TransitionTimingFunction { get { return new TransitionTimingFunction(); } }

        public static VerticalAlign VerticalAlign { get { return new VerticalAlign(); } }
        public static Visibility Visibility { get { return new Visibility(); } }

        public static WebkitTransform WebkitTransform { get { return new WebkitTransform(); } }
        public static WhiteSpace WhiteSpace { get { return new WhiteSpace(); } }
        public static Width Width { get { return new Width(); } }

        public static ZIndex ZIndex { get { return new ZIndex(); } }


    }
}
