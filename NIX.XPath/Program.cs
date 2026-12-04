namespace NIX.XPath;

public class ShopPageLocators
{
    // Shop menu button by name
    private string ShopMenuButtonByNameXpath(string name) => $"//div[contains(@class, 'shop-menu')]//a[normalize-space(text())='{name}']";
    private readonly string CartLinkCss = "#header a[href='/view_cart']";

    // Category link
    private string CategoryLinkByGroupAndNameXpath(string group, string name) => $"//div[@class='panel panel-default' and .//a[normalize-space(.)='{group}']]//a[normalize-space(.)='{name}']";
    private string CategoryLinkByGroupAndIndexCss(string group, int index) => $"#{group} ul li:nth-child({index}) a";

    // Mast & Harbour
    private string BrandCountLocatorXpath(string brandName) => $"//div[@class='brands-name']//a[normalize-space(text()[last()])='{brandName}']/span[@class='pull-right']";
    private string BrandCountLocatorCss(string brandName) => $"a[href*='/brand_products/{brandName}'] span.pull-right";

    // Product tile
    private string ProductTileByNameXpath(string productName) => $"//div[@class='features_items']//div[@class='product-image-wrapper'][.//p[normalize-space(.)='{productName}']]";
    private string ProductTileByIndexCss(int index) => $".features_items .col-sm-4:nth-of-type({index + 1})";

    // Add to cart - static
    private string AddToCartStaticXpath(string productName) => $"{ProductTileByNameXpath(productName)}//div[contains(@class, 'productinfo')]//a[normalize-space(text())='Add to cart']";
    private string AddToCartStaticCss(int index) => $"{ProductTileByIndexCss(index)} .productinfo a.add-to-cart";

    // Add to cart - overlay
    private string AddToCartOverlayXpath(string productName) => $"{ProductTileByNameXpath(productName)}//div[@class='product-overlay']//a[normalize-space(text())='Add to cart']";
    private string AddToCartOverlayCss(int index) => $"{ProductTileByIndexCss(index)} .product-overlay a.add-to-cart";

    // View Product
    private string ViewProductXpath(string productName) => $"{ProductTileByNameXpath(productName)}//div[@class='choose']//a";
    private string ViewProductCss(int index) => $"{ProductTileByIndexCss(index)} .choose a";

    // Subscription email input
    private readonly string SubscribeEmailXpath = "//input[@id='susbscribe_email']";
    private readonly string SubscribeEmailCss = "#susbscribe_email";

    // Footer copyright text
    private readonly string FooterCopyrightXpath = "//div[@class='footer-bottom']//p[@class='pull-left']";
    private readonly string FooterCopyrightCss = ".footer-bottom p.pull-left";

    // Scroll to top arrow
    private readonly string ScrollUpXpath = "//a[@id='scrollUp']";
    private readonly string ScrollUpCss = "#scrollUp";
}