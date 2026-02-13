using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ApexAlliance.Keepa.Helpers
{
    public class KeepaProductsHelper
    {
        public static PreparedDataForInsert GetProductsToInsert(KeepaParseProductsModel model)
        {
            var productsResponse = GetProducts(model);
            var preparedDataForInsert = PrepareDataForInsert(productsResponse.products, model.Locale);
            return preparedDataForInsert;
        }

        public static KeepaProductsResponse GetProducts(KeepaParseProductsModel model)
        {
            var asins = string.Join(",", model.Asins);
            var client = new RestClient(model.ApiUrl + "/product?key=" + model.ApiKey + "&domain=" + model.DomainId.ToString() + "&asin=" + asins + "&stats=90&rating=1&buybox=1&offers=20&rental=1&history=1&days=90");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            IRestResponse response = client.Execute(request);
            var productsResponse = JsonConvert.DeserializeObject<KeepaProductsResponse>(response.Content);
            return productsResponse;
        }

        public static PreparedDataForInsert PrepareDataForInsert(List<KeepaProductObject> productsToPrepare, string locale)
        {
            var productsToInsert = new List<KeepaProductDbModel>();
            var fbtItemsToInsert = new List<KeepaProductFrequentlyBoughtTogether>();
            var promotionsToInsert = new List<KeepaProductPromotionDbModel>();
            var variationsToInsert = new List<KeepaProductVariationDbModel>();
            var eanListToInsert = new List<KeepaProductEanListDbModel>();
            var upcListToInsert = new List<KeepaProductUpcListDbModel>();

            if (productsToPrepare != null && productsToPrepare.Count() > 0)
            {
                foreach (var productToPrepare in productsToPrepare)
                {
                    var productToInsert = new KeepaProductDbModel();
                    var stats = productToPrepare.stats;

                    productToInsert.ref_id = Guid.NewGuid().ToString();
                    productToInsert.locale = locale;
                    productToInsert.image = productToPrepare.imagesCSV;
                    productToInsert.title = productToPrepare.title;
                    productToInsert.brand = productToPrepare.brand;
                    productToInsert.asin = productToPrepare.asin;
                    productToInsert.review_rating = ((decimal)stats.current[16] / 10) < 0 ? null : ((decimal)stats.current[16] / 10).ToString();
                    productToInsert.review_count = ((decimal)stats.current[17] < 0) ? null : ((decimal)stats.current[17]).ToString();
                    productToInsert.review_count_30_day_avg = ((decimal)stats.avg30[17] < 0) ? null : ((decimal)stats.avg30[17]).ToString();
                    productToInsert.review_count_90_day_avg = ((decimal)stats.avg90[17] < 0) ? null : ((decimal)stats.avg90[17]).ToString();
                    productToInsert.review_count_180_day_avg = ((decimal)stats.avg180[17] < 0) ? null : ((decimal)stats.avg180[17]).ToString();
                    productToInsert.bsr_current = ((decimal)stats.current[3] < 0) ? null : ((decimal)stats.current[3]).ToString();
                    productToInsert.bsr_30_day_avg = ((decimal)stats.avg30[3] < 0) ? null : ((decimal)stats.avg30[3]).ToString();
                    productToInsert.bsr_90_day_avg = ((decimal)stats.avg90[3] < 0) ? null : ((decimal)stats.avg90[3]).ToString();
                    productToInsert.bsr_180_day_avg = ((decimal)stats.avg180[3] < 0) ? null : ((decimal)stats.avg180[3]).ToString();
                    productToInsert.offer_cnt_new_fba = (decimal)stats.offerCountFBA < 0 ? null : ((decimal)stats.offerCountFBA).ToString();
                    productToInsert.offer_cnt_new_fbm = (decimal)stats.offerCountFBM < 0 ? null : ((decimal)stats.offerCountFBM).ToString();
                    productToInsert.bb_price_current = ((decimal)stats.current[18] / 100) < 0 ? null : ((decimal)stats.current[18] / 100).ToString();
                    productToInsert.bb_price_30_day_avg = ((decimal)stats.avg30[18] / 100) < 0 ? null : ((decimal)stats.avg30[18] / 100).ToString();
                    productToInsert.bb_price_90_day_avg = ((decimal)stats.avg90[18] / 100) < 0 ? null : ((decimal)stats.avg90[18] / 100).ToString();
                    productToInsert.bb_price_180_day_avg = ((decimal)stats.avg180[18] / 100) < 0 ? null : ((decimal)stats.avg180[18] / 100).ToString();
                    productToInsert.packageHeight_cm = productToPrepare.packageHeight;
                    productToInsert.packageLength_cm = productToPrepare.packageLength;
                    productToInsert.packageWidth_cm = productToPrepare.packageWidth;
                    productToInsert.packageWeight_g = productToPrepare.packageWeight;
                    productToInsert.itemHeight_cm = productToPrepare.itemHeight;
                    productToInsert.itemLength_cm = productToPrepare.itemLength;
                    productToInsert.itemWidth_cm = productToPrepare.itemWidth;
                    productToInsert.itemWeight_g = productToPrepare.itemWeight;
                    productToInsert.manufacturer = productToPrepare.manufacturer;
                    productToInsert.has_reviews = productToPrepare.hasReviews;
                    productToInsert.product_group = productToPrepare.productGroup;
                    productToInsert.part_number = productToPrepare.partNumber;
                    productToInsert.model = productToPrepare.model;
                    productToInsert.color = productToPrepare.color;
                    productToInsert.size = productToPrepare.size;
                    productToInsert.edition = productToPrepare.edition;
                    productToInsert.format = productToPrepare.format;
                    productToInsert.package_quantity = productToPrepare.packageQuantity;
                    productToInsert.is_adult_product = productToPrepare.isAdultProduct;
                    productToInsert.is_eligible_for_trade_in = productToPrepare.isEligibleForTradeIn;
                    productToInsert.is_eligible_for_super_saver_shipping = productToPrepare.isEligibleForSuperSaverShipping;
                    productToInsert.is_redirect_asin = productToPrepare.isRedirectASIN;
                    productToInsert.is_sns = productToPrepare.isSNS;
                    productToInsert.availability_amazon = productToPrepare.availabilityAmazon;
                    productToInsert.new_price_is_map = productToPrepare.newPriceIsMAP;
                    productToInsert.sales_rank_reference = productToPrepare.salesRankReference == null ? null : productToPrepare.salesRankReference.ToString();
                    productToInsert.offers_successful = productToPrepare.offersSuccessful;
                    productToInsert.live_offers_order = productToPrepare.liveOffersOrder == null ? null : productToPrepare.liveOffersOrder.ToString();

                    if (productToPrepare.fbaFees != null)
                    {
                        productToInsert.fba_fee = ((decimal)productToPrepare.fbaFees.pickAndPackFee / 100).ToString();
                    }

                    if (productToPrepare.categories != null && productToPrepare.categories.Count() > 0)
                    {
                        var subcategory = productToPrepare.categories[0].ToString();
                        if (productToPrepare.salesRanks != null && productToPrepare.salesRanks.Any(x => x.Key == subcategory) && productToPrepare.salesRanks[subcategory].Count() > 0)
                        {
                            var arrayCount = productToPrepare.salesRanks[subcategory].Count();
                            productToInsert.bsr_subcategory = productToPrepare.salesRanks[subcategory][arrayCount - 1].ToString();
                        }
                    }

                    string categoriesTree = null;
                    string rootCategory = null;
                    string categoriesSub = null;
                    if (productToPrepare.categoryTree != null && productToPrepare.categoryTree.Count() > 0)
                    {
                        var categories = productToPrepare.categoryTree;
                        for (int i = 0; i < categories.Count(); i++)
                        {
                            var category = categories[i];
                            if (i == 0)
                            {
                                rootCategory = category.name;
                            }
                            if (i == (categories.Count() - 1))
                            {
                                categoriesSub = category.name;
                            }
                            categoriesTree += category.name;
                            if (i < (categories.Count() - 1))
                            {
                                categoriesTree += " > ";
                            }
                        }
                    }

                    productToInsert.categories_tree = categoriesTree;
                    productToInsert.root_category = rootCategory;
                    productToInsert.subcategory = categoriesSub;

                    if (productToPrepare.frequentlyBoughtTogether != null && productToPrepare.frequentlyBoughtTogether.Count() > 0)
                    {
                        productToPrepare.frequentlyBoughtTogether.ForEach((fbtAsin) =>
                        {
                            fbtItemsToInsert.Add(new KeepaProductFrequentlyBoughtTogether() { ref_id = productToInsert.ref_id, asin = fbtAsin });
                        });
                    }

                    if (productToPrepare.promotions != null && productToPrepare.promotions.Count() > 0)
                    {
                        productToPrepare.promotions.ForEach((promotion) =>
                        {
                            promotionsToInsert.Add(new KeepaProductPromotionDbModel()
                            {
                                ref_id = productToInsert.ref_id,
                                amount = promotion.amount,
                                discount_percent = promotion.discountPercent,
                                type = promotion.type
                            });
                        });
                    }

                    if (productToPrepare.variations != null && productToPrepare.variations.Count() > 0)
                    {
                        productToPrepare.variations.ForEach((variation) =>
                        {
                            if (variation.attributes != null && variation.attributes.Count() > 0)
                            {
                                variation.attributes.ForEach((variationAttribute) =>
                                {
                                    variationsToInsert.Add(new KeepaProductVariationDbModel()
                                    {
                                        ref_id = productToInsert.ref_id,
                                        asin = variation.asin,
                                        dimension = variationAttribute.dimension,
                                        value = variationAttribute.value
                                    });
                                });
                            }
                        });
                    }

                    if (productToPrepare.eanList != null && productToPrepare.eanList.Count() > 0)
                    {
                        productToPrepare.eanList.ForEach((ean) =>
                        {
                            eanListToInsert.Add(new KeepaProductEanListDbModel() { ref_id = productToInsert.ref_id, ean = ean });
                        });
                    }

                    if (productToPrepare.upcList != null && productToPrepare.upcList.Count() > 0)
                    {
                        productToPrepare.upcList.ForEach((upc) =>
                        {
                            upcListToInsert.Add(new KeepaProductUpcListDbModel() { ref_id = productToInsert.ref_id, upc = upc });
                        });
                    }

                    productsToInsert.Add(productToInsert);
                }
            }

            return new PreparedDataForInsert()
            {
                Products = productsToInsert,
                FbtItems = fbtItemsToInsert,
                Promotions = promotionsToInsert,
                Variations = variationsToInsert,
                EanList = eanListToInsert,
                UpcList = upcListToInsert
            };
        }
    }
}
